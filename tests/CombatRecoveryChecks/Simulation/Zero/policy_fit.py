"""On-policy training. The only game reward is the terminal outcome."""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
import tempfile

import numpy as np
import torch

from cuda_arena import digest, read
from promote import decode
from unified_fit import HISTORY, audit, pool, objective
from team_train import TeamNet
# Keep the training model and its auxiliary interface on the same revision,
# including during long trajectory loads.
from outcome_targets import OutcomePrediction


def history_validation(ids):
    blocks = [pool(name, ids, validation_only=True) for name in HISTORY]
    hashes = {name:hashlib.sha256(block.numpy()).hexdigest()
              for name,block in zip(HISTORY, blocks, strict=True)}
    return torch.cat(blocks).cuda(), hashes


def restore(folder, name="parent"):
    # Existing embeddings were fitted on the incumbent's frozen probe inputs.
    # Reuse the input table, not the current simulator's remeasured probes.
    model = TeamNet(folder/f"{name}.net", allies=True)
    saved = torch.load(folder/f"{name}.pt", map_location="cpu", weights_only=True)
    if saved["keys"] != model.ids:
        raise ValueError("checkpoint vocabulary changed")
    model.features = saved["state"]["features"]
    model.shared = torch.nn.Linear(model.features.size(1), 8, bias=False)
    model.load_state_dict(saved["state"], strict=True)
    model = model.cuda().eval()
    # Legal-action probabilities alone cannot detect a mismatched value head.
    n = len(model.ids)+1
    raw = np.fromfile(folder/f"{name}.net", "<f4")
    sample = torch.from_numpy(raw[-n-model.width-192:-n]).cuda()[None]
    with torch.no_grad():
        np.testing.assert_allclose(model(sample)[0].cpu().numpy(), raw[-n:], atol=1e-4, rtol=0)
    return model


def trajectories(folder, net, intent_rows=None):
    path = folder / "play"
    meta, proof = (read(path / name) for name in ("starts.json", "cuda.json"))
    if (meta.get("temperature", 1) != proof.get("temperature", 1)
            or not .1 <= proof.get("temperature", 1) <= 2
            or not all(m.get("policyOnly") is True and m["visits"] == 0 and m["backend"] == "cuda"
                for m in (meta, proof)) or meta["keys"] != net.ids or meta["seed"] != proof["seed"]
            or proof["games"] != len(meta["starts"]) or not 0 <= proof["cuda"]["ReferenceError"] < 1e-4):
        raise ValueError("expected zero-search self-play from the current policy")
    width = net.width + 192
    league = bool(meta.get("league"))
    if league != bool(proof.get("league")):
        raise ValueError("inconsistent opponent protocol")
    if league and (meta.get("opponentHash") != proof.get("opponentHash") or
                   digest(folder/"opponent.net") != (proof.get("opponentHash") or "").lower()):
        raise ValueError("frozen opponent changed")
    shape = (proof["decisions"], width + len(net.ids) + 1)
    # Large rosters can require more host commit than the machine has free.
    # Keep the original float32 values and sampling order. Only active pages
    # need to stay resident, and no uncompressed cache survives the process.
    if shape[0] * shape[1] * 4 > 12 * 1024**3:
        with tempfile.TemporaryFile() as backing:
            rows = np.memmap(backing, mode="w+", shape=shape, dtype=np.float32)
    else:
        rows = np.empty(shape, dtype=np.float32)
    choices = np.empty(len(rows), dtype=np.int64)
    offset = finished = steps = 0
    ends = []
    for i, start in enumerate(meta["starts"]):
        game = read(path / f"game-{i:04}.json")
        spar = league and i % 4 >= 2
        if start["i"] != i or game["i"] != i or game["vsLive"] != spar or game["rows"]:
            raise ValueError("unexpected opponent or extra labels")
        if league and (game["learnerLeft"] != (i%2==0) or game["scripted"] != (i%16>=14)):
            raise ValueError("incorrect league seat or opponent style")
        steps += len(game["steps"])
        if game["result"] is None:
            continue
        end = offset + len(game["choices"])
        with gzip.open(path / f"turns-{i:04}.bin.gz") as stream:
            batch = np.frombuffer(stream.read(), "<f4").reshape(-1, rows.shape[1])
        if (not len(batch) or len(batch) != end-offset or not np.isfinite(batch).all() or game["result"] not in (-1, 0, 1)
                or not np.all(np.abs(batch[:, -1]) == abs(game["result"]))):
            raise ValueError("invalid terminal rows")
        choices[offset:end] = game["choices"]
        if intent_rows is not None:
            from intent_targets import targets
            intent_rows.append(targets(game))
        if spar and not np.all(batch[:,-1] == game["result"]*(1 if i%2==0 else -1)):
            raise ValueError("frozen opponent decisions in training data")
        rows[offset:end] = batch
        offset, finished = end, finished+1
        ends.append(end)
    if (offset != len(rows) or finished != proof["finished"] or 2*steps != proof["cuda"]["Rows"]
            or not len(rows) or choices.min() <= 0 or choices.max() >= len(net.ids)):
        raise ValueError("missing visits, decisions or terminal outcomes")
    # Keep long runs in host RAM. Only the current minibatch needs GPU storage.
    return torch.from_numpy(rows), torch.from_numpy(choices), proof, ends


def clipped_loss(pred, legal, keys, old_logp, advantage, reward, temperature=1,
                 *, prior=None, kl_weight=0., value_weight=.25):
    logp = (pred[:, :-1]/temperature).masked_fill(~legal, -torch.inf).log_softmax(1)
    ratio = (logp.gather(1, keys[:, None]).squeeze(1) - old_logp).exp()
    policy = torch.minimum(ratio * advantage, ratio.clamp(.8, 1.2) * advantage)
    value = (pred[:, -1].tanh() - reward).square()
    loss = value_weight * value - policy
    if kl_weight:
        # PPO clips only the chosen action. Constrain the full legal distribution on
        # the same rollout, including actions that were not sampled in this game.
        p = prior.masked_fill(~legal, 0)
        loss = loss + kl_weight * (p * (p.clamp_min(1e-30).log() -
                                      logp.masked_fill(~legal, 0))).sum(1)
    return loss.mean()


@torch.no_grad()
def behavior(model, data, choices, temperature):
    probs = data[:, model.width+192:-1]
    legal = probs >= 0
    prior = probs.gather(1, choices[:, None]).squeeze(1)
    # A full action-probability copy can take several GB on long self-play runs.
    if not (prior > 0).all():
        raise ValueError("invalid legal-action mask or behavior probability")
    values = []
    device = next(model.parameters()).device
    error = torch.zeros((), device=device)
    normalized = torch.ones((), device=device, dtype=torch.bool)
    for batch in data.split(1024):
        batch = batch.to(device)
        pred = model(batch)
        actual = batch[:, model.width+192:-1]
        expected = (pred[:, :-1]/temperature).masked_fill(actual < 0, -torch.inf).softmax(1)
        p = actual.clamp_min(0)
        totals = p.sum(1)
        normalized &= torch.isclose(totals, torch.ones_like(totals), atol=1e-5).all()
        error = torch.maximum(error, (expected-p).abs().max())
        values.append(pred[:, -1].tanh())
    if not normalized:
        raise ValueError("invalid legal-action mask or behavior probability")
    if not error < 1e-4:
        raise ValueError(f"checkpoint does not match behavior policy ({error.item()})")
    # A state baseline reduces variance. Both actors get the result from their own seat.
    return legal, prior.log(), data[:, -1] - torch.cat(values).to(data.device), error.item()


def temporal_advantages(rewards, residuals, ends, trace):
    """Undiscounted generalized advantage estimation between a seat's own decisions."""
    if not 0 <= trace <= 1:
        raise ValueError("trace must be between 0 and 1")
    if trace == 1:
        return residuals
    labels = rewards.cpu().numpy()
    result = residuals.cpu().numpy().copy()
    begin = 0
    for end in ends:
        # In a decisive game, winning and losing seats have opposite labels.
        # A draw does not identify the seats; keep its Monte Carlo advantage.
        if labels[begin]:
            future = {}
            for i in range(end-1, begin-1, -1):
                seat = labels[i]
                delta = result[i]
                result[i] = delta - future.get(seat, 0.)
                future[seat] = delta - trace*result[i]
        begin = end
    return torch.as_tensor(result, device=rewards.device)


def policy_stats(logits, probs, choices, temperature):
    legal = probs >= 0
    p = probs.clamp_min(0)
    logp = p.clamp_min(1e-30).log()
    new = (logits/temperature).masked_fill(~legal,-torch.inf).log_softmax(1).masked_fill(~legal,0)
    change = (new-logp).gather(1,choices[:,None]).squeeze(1)
    return torch.stack(((p*(logp-new)).sum(1), -(p*logp).sum(1),
                        ((change.exp()-1).abs()>.2).float(),
                        (p.argmax(1)!=choices).float()),1)


@torch.no_grad()
def movement(model, data, choices, temperature):
    parts = []
    for batch, keys in zip(data.split(1024), choices.split(1024), strict=True):
        batch = batch.cuda()
        parts.append(policy_stats(model(batch)[:,:-1], batch[:,model.width+192:-1],
                                  keys.cuda(), temperature))
    stats = torch.cat(parts).mean(0)
    if not torch.isfinite(stats).all():
        raise ValueError("invalid PPO diagnostics")
    return dict(zip(("kl","entropy","clipped","sampled_non_greedy"),stats.tolist()))


def strip_legacy_marks(memory, ids):
    # Archived training games predate context columns. Slots 4,5 carried
    # species-specific counters in the old observation. Never train on them
    # when the simulator now supplies skill effects. Keep the audit set intact.
    from expand import SKILL_EFFECT_BASE
    if SKILL_EFFECT_BASE in ids:
        stride = 90 + 3*len(ids)
        for start in (8, 8+stride):
            memory[:,start:start+2] = 0


def train(folder, output, epochs=3, lr=3e-5, seed=9091, batch_size=1024, trace=1., max_kl=0.,
          kl_weight=0., value_weight=.25, outcome_weight=0., replay_weight=0., context_rate=1.,
          normalize_targets=True, action_head=False, action_rate=1., action_local=None, hybrid=False,
          intent_weight=0., intent_per_pet=False, hybrid_width=None):
    if intent_per_pet and not intent_weight:
        raise ValueError("per-pet prediction requires a positive intent weight")
    if not 0 <= intent_weight <= 1 or (intent_weight and not outcome_weight):
        raise ValueError("reply prediction needs future observations")
    if not 0 < context_rate <= 100:
        raise ValueError("invalid context learning rate multiplier")
    if not 0 <= replay_weight <= 10:
        raise ValueError("invalid self-play replay weight")
    if not 0 <= outcome_weight <= 10:
        raise ValueError("invalid outcome weight")
    if not 0 <= kl_weight <= 100 or not 0 < value_weight <= 10:
        raise ValueError("invalid loss weights")
    if epochs < 1 or batch_size < 1 or not 0 < lr < 1 or not 0 <= max_kl < 1:
        raise ValueError("invalid optimizer settings")
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    torch.manual_seed(seed)
    model = restore(folder)
    if action_head:
        model.enable_action_head()
    if hybrid or hybrid_width is not None:
        model.enable_hybrid(hybrid_width or (model.hybrid.width if model.hybrid else 16))
    if action_local is None:
        action_local=model.action_head is not None and outcome_weight>0
    if action_local and (model.action_head is None or not outcome_weight):
        raise ValueError("local outcomes need a ZER8 model and auxiliary loss")
    if not 0<action_rate<=100 or (action_rate!=1 and model.action_head is None):
        raise ValueError("invalid action branch rate")
    if not all(p.requires_grad for p in model.parameters()):
        raise ValueError("full-parameter self-play requires all parameters to be trainable")
    output.mkdir(parents=True, exist_ok=False)
    intent_rows=[] if intent_weight else None
    data, choices, proof, ends = trajectories(folder, model,intent_rows)
    temperature=proof.get("temperature", 1)
    legal, old, advantages, error = behavior(model, data, choices, temperature)
    advantages = temporal_advantages(data[:, -1], advantages, ends, trace)
    # History validation games never contribute gradients. The last tenth of
    # self-play games is held out only from the auxiliary losses.
    valid, history_hashes = history_validation(model.ids)
    baseline, top = audit(model, valid)
    memory = None
    if replay_weight:
        blocks = []
        for name in HISTORY:
            past, held = pool(name, model.ids)
            if hashlib.sha256(held.numpy()).hexdigest()!=history_hashes[name]:
                raise ValueError("self-play validation split changed")
            # One fixed random subset of each training partition limits host memory.
            take=torch.randperm(len(past),generator=torch.Generator().manual_seed(seed+len(blocks)))[:4096]
            blocks.append(past[take])
            del past,held
        memory = torch.cat(blocks)
        strip_legacy_marks(memory, model.ids)
        del blocks
    stats = dict(algorithm="terminal-ppo", source=str(folder), parent=digest(folder/"parent.net"),
                 games=proof["games"], finished=proof["finished"], decisions=len(data), visits=0,
                 trainable_parameters=sum(p.numel() for p in model.parameters()),
                 behavior_error=error, temperature=temperature, trace=trace, seed=seed, lr=lr, batch=batch_size, valid=len(valid),
                 parent_pt=digest(folder/"parent.pt"), history=history_hashes,
                 max_kl=max_kl, kl_weight=kl_weight, value_weight=value_weight, baseline=baseline, epochs=[])
    future = None
    if proof.get("league"):
        stats.update(league=True,opponent_sha256=proof["opponentHash"].lower())
    from expand import SKILL_EFFECT_BASE, ENDGAME_KEY
    if ENDGAME_KEY in model.ids:
        if (proof.get("adjudication")!="pp-180-mean-ratio-v1" or
                sum(proof["endings"].values())!=proof["games"] or proof["endings"]["Playing"]):
            raise ValueError("missing or incomplete PP and 180-round adjudication")
        stats.update(adjudication=proof["adjudication"],endings=proof["endings"])
    if SKILL_EFFECT_BASE in model.ids:
        if proof.get("roundLimit") != 180 or trace != 1:
            raise ValueError("dynamic skill training requires 180 rounds and full terminal credit")
        stats.update(skill_effects=True, round_limit=180, legacy_marks_removed=True)
    if memory is not None:
        stats.update(replay_weight=replay_weight,replay_train_rows=len(memory))
    if outcome_weight:
        future = OutcomePrediction(model,data,ends,normalize=normalize_targets,action_local=action_local)
        stats.update(outcome_weight=outcome_weight,auxiliary_train_rows=future.cut,normalize_targets=normalize_targets)
        auxiliary=list(future.head.parameters())
        if intent_weight:
            from intent_targets import Intent
            with torch.random.fork_rng(devices=[]):
                intent=Intent(model,per_pet=intent_per_pet).cuda()
            stats["intent_per_pet"]=intent_per_pet
            targets=torch.from_numpy(np.concatenate(intent_rows))
            if len(targets)!=len(data): raise ValueError("missing opponent labels")
            auxiliary.extend(intent.parameters())
            stats.update(intent_weight=intent_weight,intent_labels=(targets[:future.cut]>=0).sum(0).tolist())
        aux_optimizer = torch.optim.AdamW(auxiliary,lr=.002)
    print(stats, flush=True)
    if model.action_head is not None:
        stats.update(architecture="ZER8",action_rate=action_rate,action_local=action_local)
        if model.hybrid is not None:
            stats.update(architecture="ZER9" if model.hybrid.width==16 else "ZER10",
                         hybrid_width=model.hybrid.width,hybrid_parameters=sum(p.numel() for p in model.hybrid.parameters()))
        groups=[dict(params=[p for name,p in model.named_parameters() if name.startswith(("action_head.","hybrid."))==flag],
                     lr=lr*(action_rate if flag else 1)) for flag in (False,True)]
        optimizer=torch.optim.AdamW(groups,lr=lr)
    else:
        optimizer = torch.optim.AdamW(model.parameters(), lr=lr)
    fresh = None
    if context_rate != 1:
        from expand import new_context_columns, BATTLE_CONTEXT
        columns = new_context_columns([BATTLE_CONTEXT], model.ids)
        fresh = torch.tensor(columns,device="cuda",dtype=torch.long)
        stats.update(context_rate=context_rate,context_columns=len(columns))
        projection = model.trunk[0].weight
    for epoch in range(1, epochs+1):
        origin = [p.detach().clone() for p in model.parameters()] if max_kl else None
        model.train()
        for ix in torch.randperm(len(data), device="cuda").cpu().split(batch_size):
            optimizer.zero_grad(set_to_none=True)
            batch = data[ix].cuda()
            if future:
                aux_optimizer.zero_grad(set_to_none=True)
                pred,latent,*opponents = model(batch,return_latent=True,return_opponents=intent_per_pet,
                                    latent_choice=choices[ix].cuda() if action_local else None)
            else:
                pred = model(batch)
            loss = clipped_loss(pred, legal[ix].cuda(), choices[ix].cuda(),
                                old[ix].cuda(), advantages[ix].cuda(), batch[:, -1], temperature,
                                prior=batch[:,model.width+192:-1], kl_weight=kl_weight,
                                value_weight=value_weight)
            if future:
                loss = loss + outcome_weight*future.loss(latent,model.tables()[choices[ix].cuda()],ix)
                if intent_weight:
                    labels=targets[ix].masked_fill((ix>=future.cut)[:,None],-1).cuda()
                    loss=loss+intent_weight*intent.loss(latent,model.tables()[choices[ix].cuda()],labels,*opponents)
            if memory is not None:
                past = memory[torch.randint(len(memory),(max(1,len(ix)//4),))].cuda()
                ce,mse = objective(model,past,False).mean(0)
                loss = loss + replay_weight*(ce+value_weight*mse)
            loss.backward()
            torch.nn.utils.clip_grad_norm_(model.parameters(), 1., error_if_nonfinite=True)
            if fresh is not None:
                prior_columns = projection.detach().index_select(1,fresh)
            optimizer.step()
            if fresh is not None:
                with torch.no_grad():
                    step = projection.index_select(1,fresh)-prior_columns
                    projection.index_copy_(1,fresh,prior_columns+context_rate*step)
            if future:
                aux_optimizer.step()
        model.eval()
        stats_after = movement(model, data, choices, temperature)
        # Backtrack on this rollout only. Never use historical labels to steer a gradient.
        fraction = 1.
        while max_kl and stats_after["kl"] > max_kl:
            if fraction <= 1/128:
                raise ValueError("policy step exceeds KL budget")
            fraction *= .5
            with torch.no_grad():
                for p, old_param in zip(model.parameters(),origin,strict=True):
                    p.lerp_(old_param,.5)
            stats_after = movement(model, data, choices, temperature)
        score, selected = audit(model, valid)
        score.update(rollout=stats_after, step_fraction=fraction)
        if future:
            score["outcomes"] = future.review(model,data,choices)
            torch.save(future.head.state_dict(),output/f"e{epoch}.outcome.pt")
            if intent_weight:
                score["intent"]=intent.review(model,data,choices,targets,future.cut)
                torch.save(intent.state_dict(),output/f"e{epoch}.intent.pt")
        path = output / f"e{epoch}.net"
        model.write(path, data[:1].cuda())
        keys, predict = decode(path.read_bytes())
        if keys != model.ids:
            raise ValueError("exported vocabulary differs")
        sample = data[:192].cpu().numpy()
        with torch.no_grad():
            np.testing.assert_allclose(predict(sample[:, :model.width], sample[:, model.width:model.width+192]),
                                       model(data[:192].cuda()).cpu().numpy(), atol=1e-4, rtol=0)
        torch.save(dict(keys=model.ids, state=model.state_dict()), path.with_suffix(".pt"))
        score.update(epoch=epoch, sha256=digest(path), changed=int((top != selected).sum()),
                     passed=all(score[k] <= baseline[k] for k in ("ce","mse")))
        print(score, flush=True)
        stats["epochs"].append(score)
        (output/"fit.json").write_text(json.dumps(stats, indent=2), encoding="utf8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--epochs", type=int, default=3)
    parser.add_argument("--lr", type=float, default=3e-5)
    parser.add_argument("--seed", type=int, default=9091)
    parser.add_argument("--batch-size", type=int, default=1024)
    parser.add_argument("--trace", type=float, default=1.)
    parser.add_argument("--max-kl", type=float, default=0.)
    parser.add_argument("--kl-weight", type=float, default=0.)
    parser.add_argument("--value-weight", type=float, default=.25)
    parser.add_argument("--outcome-weight", type=float, default=0.)
    parser.add_argument("--intent-weight", type=float, default=0.)
    parser.add_argument("--intent-per-pet",action="store_true")
    parser.add_argument("--replay-weight", type=float, default=0.)
    parser.add_argument("--context-rate", type=float, default=1.)
    parser.add_argument("--normalize-targets",action=argparse.BooleanOptionalAction,default=True)
    parser.add_argument("--action-head",action="store_true")
    parser.add_argument("--hybrid",action="store_true")
    parser.add_argument("--hybrid-width",type=int,choices=(16,32))
    parser.add_argument("--action-rate",type=float,default=1.)
    parser.add_argument("--action-local",action=argparse.BooleanOptionalAction,default=None)
    train(**vars(parser.parse_args()))
