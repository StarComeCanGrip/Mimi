import unittest
from types import SimpleNamespace

import torch

from intent_targets import Intent, targets, switch_metrics


def game(slots, pairs):
    return dict(steps=[None]*len(slots), responses=slots, decisionsAt=pairs, choices=[1]*len(pairs))


class IntentTests(unittest.TestCase):
    def test_seat_and_next_step_only(self):
        data = game([[9,1],[-1,-1],[3,4],[2,-1],[1,6]],
                    [[0,0],[0,1],[1,0],[2,0],[2,1],[3,0],[4,0]])
        self.assertEqual(targets(data).tolist(),
                         [[1,-1],[9,-1],[-1,-1],[4,-1],[3,2],[-1,6],[6,-1]])
        self.assertEqual(targets(game([[0,5]],[[0,1]])).tolist(),[[0,-1]])
        with self.assertRaises(ValueError):
            targets(game([[0,5]],[[1,1]]))

    def test_no_action_leak_and_permutation(self):
        model = SimpleNamespace(output=SimpleNamespace(in_features=64),
                                head=SimpleNamespace(in_features=32))
        x = torch.randn(3,112)
        act = torch.randn(3,8)
        pets = torch.randn(3,6,18)
        pets[:,:,16:] = torch.tensor([1.,0.])
        pets[:,0,17] = 1
        pets[:,2,16] = 0
        for per_pet in [False,True]:
            net = Intent(model,per_pet=per_pet)
            scores = net(x,act,pets)
            other = net(x[:,:96],-act,pets)
            torch.testing.assert_close(scores[:,0],other[:,0])
            self.assertFalse(torch.equal(scores[:,1],other[:,1]))
            self.assertEqual(net.loss(x,act,torch.full((3,2),-1),pets).item(),0.)
            if per_pet:
                flipped = net(x,act,pets.flip(1))
                torch.testing.assert_close(scores[:,:,4:].flip(2),flipped[:,:,4:])
                self.assertTrue((scores[:,0,[4,6]] < -100).all())
                self.assertTrue((scores[:,1,4] > -100).all())

    def test_switch_destination_and_total_probability(self):
        scores = torch.zeros(2,10)
        scores[0,7] = 1
        scores[0,1] = 2
        metrics = switch_metrics(scores,torch.tensor([7,0]),torch.tensor([1,5,-1]))
        self.assertEqual(metrics['destination_correct'],1)
        self.assertEqual(metrics['prior_destination_correct'],0)
        self.assertEqual(metrics['prior_brier'],.25)
