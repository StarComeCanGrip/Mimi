import unittest
import torch
from fork_targets import advantages, outcome_loss


class ForkTests(unittest.TestCase):
    def test_only_pairs_with_different_outcomes_steer_the_policy(self):
        delta=torch.zeros(5,requires_grad=True)
        outcomes=torch.tensor([1.,.5,0.,-.5,-1.])
        loss=outcome_loss(delta,outcomes)
        loss.backward()
        torch.testing.assert_close(delta.grad,torch.tensor([-.1,-.025,0.,.025,.1]))
        torch.testing.assert_close(loss,outcome_loss(-delta,-outcomes))

    def test_terminal_difference(self):
        self.assertEqual(advantages([1,-1,1,0,-1,-1,None,1],4),(.375,3,2))
        self.assertEqual(advantages([-1,1,0,1,-1,-1,1,None],4),(-.375,3,2))
        self.assertEqual(advantages([1,1,None,-1],2),(0.,1,0))

    def test_malformed_pairs(self):
        for row in [[0,1],[0,1,1,False],[0,1,1,3]]:
            with self.assertRaises(ValueError):
                advantages(row,2)
