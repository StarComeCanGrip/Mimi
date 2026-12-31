"""Format, PP sensitivity and vocabulary tests using small synthetic weights."""
import json
from pathlib import Path
import tempfile
import unittest

import numpy as np
import torch

from expand import expand, BATTLE_CONTEXT, new_context_columns
from promote import decode
from team_train import TeamNet, remap


class ContextTests(unittest.TestCase):
    def test_preset_expansion_preserves_both_talents_and_all_moves(self):
        from unified_fit import verify_preset_coverage
        bare = dict(Id=3299, Talent=0, Moves=[3647,3648,3649,1916])
        skin = dict(bare, Talent=52)
        swapped = dict(bare, Moves=[1916,3647,3648,3649])
        alt = dict(bare, Moves=[3647,3648,3649,3297])
        verify_preset_coverage([bare,skin],[skin,swapped,alt])
        for bad in ([skin,alt], [swapped,alt], [skin,dict(bare,Id=3300)]):
            with self.assertRaisesRegex(ValueError,"lost existing loadouts"):
                verify_preset_coverage([bare,skin],bad)

    def test_credit_only_changes_sampled_actions_with_a_decisive_result(self):
        from unified_fit import outcome_policy
        p=np.tile(np.array([-.1,.25,.75,0],np.float32),(5,1))
        z=np.array([1,-1,0,-1,1])
        q=outcome_policy(p,[1,1,2,-1,2],z)
        self.assertGreater(q[0,1],.25)
        self.assertLess(q[1,1],.25)
        self.assertGreater(q[4,2],.75)
        np.testing.assert_allclose(q[2:4],p[2:4])
        np.testing.assert_array_equal(q[:,[0,3]],p[:,[0,3]])
        np.testing.assert_allclose(q.clip(min=0).sum(1),1)
        for bad in ([1],[-1,1,0,2,1],[3,1,1,1,1]):
            with self.assertRaises(ValueError):
                outcome_policy(p,bad,z)

    def test_growth_and_bench_pp(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            ids = [-2**31,0,-2378,1438,1761]
            n = len(ids)
            w = 184+6*n
            rng = np.random.default_rng(9)
            a,b,u,c = [rng.normal(0,.1,s).astype("<f4") for s in ((8,w),8,(n+1,8),n+1)]
            seed = root/"source.net"
            seed.write_bytes(b"".join(x.tobytes() for x in [
                np.array([0x5a455231,w,n,*ids,8],"<i4"),a,b,u,c,np.zeros(w,"<f4"),u@np.maximum(0,b)+c]))
            torch.manual_seed(9)
            model = TeamNet(seed)
            torch.nn.init.uniform_(model.head.weight,-.2,.2)
            data = np.zeros((2,w+192+n+1),np.float32)
            # Same team total, different reserve skill resources.
            data[:,w+16] = 3
            data[:,w+17] = 1
            data[:,w+24:w+28] = [[4,0,5,5],[4,5,5,0]]
            model.write(root/"v3.net",torch.from_numpy(data[:1]))
            _,predict = decode((root/"v3.net").read_bytes())
            y = predict(data[:,:w],data[:,w:w+192])
            np.testing.assert_allclose(y,model(torch.from_numpy(data)).detach().numpy(),atol=1e-5)
            self.assertGreater(abs(y[0]-y[1]).max(),1e-6)
            labels = [-2**31,0,-2811,-2378,1438,1761,2447]
            width = 184+6*len(labels)
            (root/"schema.json").write_text(json.dumps(dict(ids=labels,Width=width,panels=True)))
            m4 = TeamNet(root/"v3.net", matchups=True)
            np.testing.assert_allclose(y,m4(torch.from_numpy(data)).detach().numpy(),atol=1e-5)
            torch.nn.init.uniform_(m4.query.weight,-.3,.3)
            torch.nn.init.uniform_(m4.mix.weight,-.2,.2)
            data[:,w:w+3] = [3,1,1]
            data[:,w+96:w+99] = [3,.9,1]
            m4.write(root/"v4.net",torch.from_numpy(data[:1]))
            v4 = TeamNet(root/"v4.net")
            np.testing.assert_allclose(m4(torch.from_numpy(data)).detach().numpy(),
                                       v4(torch.from_numpy(data)).detach().numpy(),atol=1e-5)
            # A teammate with a usable move can affect the active pet; an
            # exhausted reserve move contributes no active skill vector.
            v5=TeamNet(root/"v4.net",allies=True)
            torch.nn.init.uniform_(v5.mix.weight,-.2,.2)
            data[:,w+24:w+28]=[[4,0,5,0],[5,0,4,0]]
            no_pp=v5(torch.from_numpy(data)).detach().numpy()
            np.testing.assert_allclose(no_pp[0],no_pp[1],atol=1e-6)
            data[:,w+25]=[3,3]
            data[:,w+27]=[-1,-1]
            use=v5(torch.from_numpy(data)).detach().numpy()
            self.assertGreater(abs(use[0]-use[1]).max(),1e-6)
            v5.write(root/"v5.net",torch.from_numpy(data[:1]))
            restored=TeamNet(root/"v5.net")
            before_attention = restored(torch.from_numpy(data)).detach().numpy()
            np.testing.assert_allclose(use,before_attention,atol=1e-5)
            restored.enable_attention()
            np.testing.assert_array_equal(before_attention,restored(torch.from_numpy(data)).detach().numpy())
            with torch.no_grad():
                for param in restored.parameters():
                    param.zero_()
                # Read row feature 1 into z[0] and score it in one Q/K channel.
                restored.pet.weight[0,8] = 1
                restored.attn_q.weight[0,0] = 1
                restored.attn_k.weight[0,0] = 2
                restored.attn_v.weight[0,0] = 3
                restored.same_side_bias.fill_(.75)
                restored.gain.fill_(1)
                restored.mix.weight[0,8] = 1
                restored.head.weight[0,0] = 1
            attn_data = np.zeros_like(data)
            attn_data[0,w:w+3] = [3,1,1]
            attn_data[0,w+16:w+19] = [4,2,0]
            attn_data[0,w+96:w+99] = [5,3,1]
            attn_data[:,w+32:w+35] = [0,100,1]
            scores = np.array([2,4,6])/np.sqrt(8) + [.75,.75,0]
            probs = np.exp(scores-scores.max())
            expected = 1 + 3*(probs@[1,2,3])/probs.sum()
            attn_tensor = torch.from_numpy(attn_data)
            result = restored(attn_tensor)
            np.testing.assert_allclose(result.detach().numpy()[:,0],[expected,0],atol=1e-6)
            result.sum().backward()
            self.assertTrue(all(torch.isfinite(p.grad).all() and p.grad.abs().sum()>0 for p in
                                (restored.attn_q.weight,restored.attn_k.weight,restored.attn_v.weight,restored.same_side_bias)))
            path6 = root/"v6.net"
            restored.write(path6,attn_tensor[:1])
            loaded = TeamNet(path6)
            self.assertTrue(loaded.attention)
            np.testing.assert_array_equal(result.detach().numpy(),loaded(attn_tensor).detach().numpy())
            _, predict6 = decode(path6.read_bytes())
            np.testing.assert_allclose(predict6(attn_data[:,:w],attn_data[:,w:w+192]),
                                       result.detach().numpy(),atol=1e-6)
            skill_data = np.repeat(attn_data[:1],3,axis=0)
            teams = skill_data[:,w:w+192].reshape(-1,12,16)
            teams[:,0,8:10] = [4,12]  # An own skill cannot enter skill attention.
            teams[0,6,8:16] = [4,6,5,-1,5,0,0,12]
            teams[0,7,8:10] = [4,12]  # This opponent pet is absent.
            teams[1,6,8:10] = [4,0]
            teams[2,6,8:10] = [4,-1]
            skill_tensor = torch.from_numpy(skill_data)
            baseline = loaded(skill_tensor).detach().numpy()
            loaded.enable_skill_attention()
            value_layer = loaded.skill_v
            loaded.enable_skill_attention()
            self.assertIs(loaded.skill_v,value_layer)
            np.testing.assert_array_equal(baseline,loaded(skill_tensor).detach().numpy())
            with torch.no_grad():
                loaded.skill_q.weight.zero_()
                loaded.skill_k.weight.zero_()
                loaded.skill_q.weight[0,0] = 1
                loaded.skill_k.weight[0,8] = 2
                loaded.skill_v.weight[0,8] = 3
                loaded.skill_v.weight[0,11] = .25
            pp = np.array([6,-1])/12
            weights = np.exp(2*expected*pp/np.sqrt(8))
            weighted_pp = weights@pp/weights.sum()
            skill_result = loaded(skill_tensor)
            aux_result, weights = loaded(skill_tensor,return_skill_weights=True)
            torch.testing.assert_close(aux_result,skill_result)
            torch.testing.assert_close(weights.sum(-1),torch.tensor([1.,0.,1.]))
            self.assertEqual(int(weights.count_nonzero()),3)
            self.assertEqual(float(weights[2,0].detach()),1.)
            np.testing.assert_allclose(skill_result.detach().numpy()[:,0],
                                       baseline[:,0]+[3*weighted_pp+.75,0,.5],atol=1e-6)
            skill_result.sum().backward()
            self.assertTrue(all(torch.isfinite(p.grad).all() and p.grad.abs().sum()>0 for p in
                                (loaded.skill_q.weight,loaded.skill_k.weight,loaded.skill_v.weight)))
            path7 = root/"v7.net"
            loaded.write(path7,skill_tensor[:1])
            self.assertEqual(len(path7.read_bytes())-len(path6.read_bytes()),768*4)
            v7 = TeamNet(path7)
            self.assertTrue(v7.skill_attention)
            np.testing.assert_array_equal(skill_result.detach().numpy(),v7(skill_tensor).detach().numpy())
            _, predict7 = decode(path7.read_bytes())
            np.testing.assert_allclose(predict7(skill_data[:,:w],teams),skill_result.detach().numpy(),atol=1e-6)
            for path in (seed,root/"v3.net",root/"v4.net",root/"v5.net",path6,path7):
                grow = root/"expanded.net"
                expand(path,grow)
                _,wide = decode(grow.read_bytes())
                source_data = skill_data if path == path7 else data
                mapped = remap(source_data,ids,labels,True).numpy()
                out = wide(mapped[:,:width],mapped[:,width:width+192])
                expected = decode(path.read_bytes())[1](source_data[:,:w],source_data[:,w:w+192])
                np.testing.assert_allclose(out[:,[0,1,3,4,5,7]],expected,atol=1e-5)
                np.testing.assert_allclose(out[:,6],out[:,0])
                if path not in (path6,path7):
                    self.assertFalse(np.allclose(out[:,6],out[:,1]))
            extended = labels + [BATTLE_CONTEXT]
            new_width = 184 + 6*len(extended)
            (root/"schema.json").write_text(json.dumps(dict(ids=extended,Width=new_width,panels=True)))
            expand(root/"v5.net",root/"context.net")
            updated = TeamNet(root/"context.net")
            cols = new_context_columns(ids,extended)
            self.assertEqual(len(cols),6)
            self.assertEqual(new_context_columns(extended,extended),[])
            mapped = remap(data,ids,extended,True)
            mapped[:,cols] = 1
            logits = updated(mapped)
            np.testing.assert_allclose(logits[:,[0,1,3,4,5,8]].detach().numpy(),use,atol=1e-5)
            logits.sum().backward()
            self.assertGreater(updated.trunk[0].weight.grad[:,cols].abs().sum().item(),0)


if __name__=="__main__":
    unittest.main()
