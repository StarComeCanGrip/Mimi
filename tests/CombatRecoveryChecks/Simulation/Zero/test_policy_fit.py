"""Small deterministic checks for zero-search training and promotion."""
import unittest

import torch
from torch import nn
from cuda_arena import verify_mirror

from policy_fit import behavior, clipped_loss, policy_stats, temporal_advantages
from policy_control import scale_context
from policy_gate import disjoint_draw, independent, league, summary, leads, verify_rng, PAIRED_RANDOM
from policy_value import fit_delta


class PolicyTests(unittest.TestCase):
    def test_legacy_counters_in_training_memory(self):
        from policy_fit import strip_legacy_marks
        from expand import SKILL_EFFECT_BASE
        x=torch.ones(2,240)
        strip_legacy_marks(x,[0,1,2])
        self.assertTrue(x.all())
        strip_legacy_marks(x,[0,1,SKILL_EFFECT_BASE])
        self.assertEqual(x.sum().item(),472)
        self.assertFalse(x[:,[8,9,107,108]].any())

    def test_same_weights_require_reversed_results_for_each_pair(self):
        verify_mirror([0,1,1,0,2,2,3,3])
        with self.assertRaises(ValueError):
            verify_mirror([0,0,1,1])  # Overall tie hides two mismatched pairs.
        with self.assertRaises(ValueError):
            verify_mirror([2,3])

    def test_promotion_requires_one_paired_seed_per_lineup(self):
        record = dict(pairedRandom=PAIRED_RANDOM, randomRepeats=1)
        verify_rng(record, PAIRED_RANDOM)
        verify_rng({}, None)  # Archived results only.
        for bad in ({}, dict(record, randomRepeats=5), dict(record, pairedRandom="unknown"),
                    dict(pairedRandom=PAIRED_RANDOM)):
            with self.assertRaises(ValueError):
                verify_rng(bad, PAIRED_RANDOM)

    def test_kl_penalty_constrains_unsampled_actions_without_illegal_gradients(self):
        pred = torch.tensor([[0.,1.,-1.,100.,.5]],requires_grad=True)
        prior = torch.tensor([[.5,.25,.25,-1.]])
        args = (pred,prior>=0,torch.tensor([0]),torch.tensor([.5]).log(),
                torch.zeros(1),torch.ones(1))
        plain = clipped_loss(*args)
        loss = clipped_loss(*args,prior=prior,kl_weight=.5)
        self.assertGreater(loss.item(),plain.item())
        loss.backward()
        self.assertTrue(torch.isfinite(pred.grad).all())
        self.assertEqual(pred.grad[0,3].item(),0)
        self.assertGreater(pred.grad[0,1].item(),0)
        self.assertLess(pred.grad[0,2].item(),0)
        self.assertLess(pred.grad[0,-1].item(),0)

    def test_value_update_uses_terminal_results(self):
        features = torch.tensor([[1.,0.],[0.,1.],[1.,0.],[0.,1.]])
        y = torch.tensor([1.,-1.,1.,-1.])
        step = fit_delta(features,torch.zeros(4),y,.1)
        # Two unit observations per column, with damping .1 * 4 on the diagonal.
        torch.testing.assert_close(step, torch.tensor([2/2.4,-2/2.4]))
        self.assertLess((torch.tanh(features@step)-y).square().mean().item(),y.square().mean().item())
        torch.testing.assert_close(fit_delta(features,torch.zeros(4),-y,.1),-step)

    def test_fresh_draw_filters_by_roster_before_evaluation(self):
        def side(start):
            return [{"Id":i} for i in range(start,start+6)]
        raw = dict(useStartSeed=True, starts=[
            dict(a=side(1),b=side(11),i=0,seed=103),
            dict(a=side(21),b=side(31),i=1,seed=104)])
        exclude = {tuple(range(11,17))}
        draw = disjoint_draw(raw,exclude,1)
        self.assertEqual(draw["starts"],raw["starts"][1:])
        with self.assertRaises(ValueError):
            disjoint_draw(raw,exclude,2)

    def test_policy_motion_ignores_illegal_moves_and_detects_drift(self):
        probs = torch.tensor([[-1., .75, .25],[-1., .25, .75]])
        logits = torch.cat([torch.full((2,1),1e5),probs[:,1:].log()*.2],1)
        chosen = torch.tensor([1,1])
        kl, entropy, clipped, exploratory = policy_stats(logits,probs,chosen,.2).mean(0)
        self.assertAlmostEqual(float(kl),0.,places=6)
        self.assertAlmostEqual(float(entropy),.562335,places=5)
        self.assertEqual(float(clipped),0.)
        self.assertEqual(float(exploratory),.5)
        moved = policy_stats(logits,probs.flip(0),chosen,.2)
        self.assertTrue(torch.all(moved[:,0] > .5))
        self.assertTrue(torch.all(moved[:,2] == 1.))

    def test_gae_respects_game_boundaries_and_unequal_seats(self):
        rewards = torch.tensor([1., -1., -1., 1., 1., 0., 0.])
        residuals = torch.tensor([.9, -.3, -.7, .6, .5, .2, -.2])
        result = temporal_advantages(rewards, residuals, [4, 5, 7], .5)
        torch.testing.assert_close(result, torch.tensor([.6, .05, -.7, .6, .5, .2, -.2]))
        torch.testing.assert_close(temporal_advantages(rewards, residuals, [4, 5, 7], 1), residuals)
        with self.assertRaises(ValueError):
            temporal_advantages(rewards, residuals, [4, 5, 7], 1.1)

    def test_winners_and_losers_get_opposite_gradients(self):
        pred = torch.tensor([[99., 0., 0., 0.]]*2, requires_grad=True)
        legal = torch.tensor([[False, True, True]]*2)
        rewards = torch.tensor([1., -1.])
        clipped_loss(pred, legal, torch.tensor([1,1]), torch.full((2,),.5).log(),
                     rewards, rewards, .5).backward()
        self.assertEqual(pred.grad[:,0].abs().sum().item(), 0)
        self.assertLess(pred.grad[0,1], 0)
        self.assertGreater(pred.grad[0,2], 0)
        self.assertLess(pred.grad[0,3], 0)
        torch.testing.assert_close(pred.grad[0], -pred.grad[1])

    def test_behavior_requires_original_distribution(self):
        net = nn.Linear(197, 4)
        net.width = 1
        nn.init.zeros_(net.weight)
        nn.init.zeros_(net.bias)
        data = torch.zeros((1,197))
        data[0,-4:] = torch.tensor([-1., .5, .5, 1.])
        self.assertEqual(behavior(net,data,torch.tensor([2]),.25)[3], 0)
        with self.assertRaises(ValueError):
            behavior(net,data,torch.tensor([0]),.25)
        data[0,-3:-1] = torch.tensor([.8,.2])
        with self.assertRaises(ValueError):
            behavior(net,data,torch.tensor([1]),.25)

    def test_control_preserves_value_and_scales_all_actions_equally(self):
        net = nn.Module()
        net.head = nn.Linear(5,4)
        net.query = nn.Linear(5,3)
        x = torch.eye(5)
        before = net.head(x)
        query = net.query(x)
        scale_context(net,.9)
        torch.testing.assert_close(net.head(x)[:,-1],before[:,-1])
        torch.testing.assert_close(net.head(x)[:,:-1],before[:,:-1]*.9)
        torch.testing.assert_close(net.query(x),query*.9)

    def test_gate_rejects_subgroup_regression_and_counts_unfinished(self):
        groups = dict(mixed=112,confirm=112,old97=224,jan01=112)
        self.assertTrue(league([0]*1120,groups)["passed"])
        near=[0,1]*560
        near[-2:]=[1,1]
        self.assertFalse(league(near,groups)["passed"])
        self.assertTrue(league(near,groups,regression=True)["passed"])
        self.assertFalse(league([0]*896+[1]*224,groups,regression=True)["passed"])
        self.assertFalse(league([0]*1119+[3],groups,regression=True)["passed"])
        self.assertFalse(league([0]*896+[1]*224,groups)["passed"])
        result = summary([0,0,0,1,2,3])
        self.assertEqual(result["totals"], [3,1,1,1])
        self.assertEqual(result["double_win"],1)
        self.assertFalse(leads(result))
        self.assertTrue(leads(summary([1,0]), allow_tie=True))

    def test_small_paired_lead_is_not_conclusive(self):
        self.assertFalse(independent([0,0]*11+[1,1]*10)["passed"])
        self.assertTrue(independent([0,0]*30+[1,1]*3)["passed"])
        self.assertTrue(independent([0,0]*30+[1,1]*3,attempt=1)["passed"])
        self.assertFalse(independent([0,0]*21+[1,1]*9,attempt=1000)["passed"])

    def test_ppo_clips_large_change_in_profitable_direction(self):
        pred = torch.tensor([[0.,4.,0.,0.]],requires_grad=True)
        loss = clipped_loss(pred,torch.tensor([[False,True,True]]),
                            torch.tensor([1]),torch.tensor([.5]).log(),
                            torch.ones(1),torch.zeros(1))
        loss.backward()
        self.assertAlmostEqual(loss.item(),-1.2,places=5)
        torch.testing.assert_close(pred.grad,torch.zeros_like(pred))


if __name__ == "__main__":
    unittest.main()
