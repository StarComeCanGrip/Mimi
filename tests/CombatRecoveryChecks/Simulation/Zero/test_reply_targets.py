import unittest
import numpy as np
import torch
from reply_targets import replies, reply_loss


class ReplyTests(unittest.TestCase):
    def setUp(self):
        rows=np.zeros((2,8+192+8+1),np.float32)
        rows[0,4:8]=[4,5,6,7]
        rows[1,4:8]=[6,7,4,5]
        teams=rows[:,8:200].reshape(2,2,6,16)
        teams[0,0,0,[0,2,8,9]]=[2,1,4,5]
        teams[0,1,0,[0,2,8,9,10,11]]=[3,1,5,-1,6,0]
        teams[0,1,1,[0,8,9,10,11]]=[7,5,2,8,1]
        teams[1]=teams[0,::-1]
        rows[:,200:-1]=-1
        rows[0,[203,204]]=[1.,0.]
        rows[1,[204,206]]=[.4,.6]
        rows[:,-1]=[1,-1]
        self.rows=rows

    def test_opposing_visits(self):
        target=replies(self.rows,8)
        expected=np.zeros_like(target)
        expected[0,0,1]=.4
        expected[0,1,0]=.6
        expected[1,0,1]=1
        np.testing.assert_array_equal(target,expected)
        # Different allocations on a reserve must give identical switch loss.
        weights=torch.zeros(1,24)
        weights[0,[0,4]] = torch.tensor([.4,.6])
        a=reply_loss(weights,torch.tensor(target[:1]))
        weights[0,4:6]=.3
        weights.requires_grad_()
        b=reply_loss(weights,torch.tensor(target[:1]))
        self.assertEqual(float(a),float(b.detach()))
        b.backward()
        self.assertTrue(torch.isfinite(weights.grad).all())
        self.assertEqual(float(weights.grad[0,4]),float(weights.grad[0,5]))

    def test_missing_or_ambiguous(self):
        self.assertFalse(replies(self.rows[:1],8).any())
        self.assertFalse(replies(self.rows[[0,1,0]],8).any())
        for col in [0,5,15,125,-1]:
            changed=self.rows.copy()
            changed[1,col]+=1
            self.assertFalse(replies(changed,8).any())
        self.assertEqual(float(reply_loss(torch.zeros(2,24),torch.zeros(2,6,5))),0)

    def test_masks_unknown_and_empty_pp(self):
        self.rows[1,205]=.2
        self.rows[1,206]=.4
        target=replies(self.rows,8)
        self.assertAlmostEqual(target[0,0,1],.4)
        self.assertEqual(target[0,0,2],0)
