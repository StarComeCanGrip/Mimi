import unittest
import torch
from outcome_targets import future_rows, observation
from expand import BATTLE_CONTEXT, MARK_BASE


class OutcomeTests(unittest.TestCase):
    def test_dynamic_effects_both_sides_without_private_counters(self):
        from expand import SKILL_EFFECT_BASE, SKILL_EFFECT_COLUMNS, SLOT_BASE, TARGET_BASE
        ids = [-2**31,0,3814,MARK_BASE+17,SLOT_BASE,TARGET_BASE,
               *range(SKILL_EFFECT_BASE,SKILL_EFFECT_BASE+SKILL_EFFECT_COLUMNS)]
        n = len(ids)
        data = torch.zeros(1,184+6*n+192+n+1)
        for side in range(2):
            base = 24+side*(90+3*n)
            for key in (MARK_BASE+17,SLOT_BASE,TARGET_BASE):
                data[0,base+ids.index(key)+n] = 7
            data[0,base+ids.index(SKILL_EFFECT_BASE)+n] = 1+side
            data[0,base+ids.index(SKILL_EFFECT_BASE+3)] = 3
        self.assertEqual(observation(data,ids).sum().item(),9)
        with self.assertRaises(ValueError):
            observation(data,ids[:-1])

    def test_only_same_seat_and_game(self):
        rows = future_rows([1,-1,-1,1,1,1,1,1,0,0,-1], [7,8,10,11])
        self.assertEqual(rows[:,0].tolist(),[3,2,-1,4,5,6,-1,-1,-1,-1,-1])
        self.assertEqual(rows[:,1].tolist(),[6]+[-1]*10)

    def test_no_actions_or_results_in_observations(self):
        ids = [-2**31,0,-1,3,BATTLE_CONTEXT,MARK_BASE+1]
        width = 184+6*len(ids)
        x = torch.zeros(2,width+192+len(ids)+1)
        x[0,width+192:] = 1
        self.assertFalse(observation(x,ids).any())
        x[1,4+20+ids.index(BATTLE_CONTEXT)] = 1
        x[1,4+20+ids.index(MARK_BASE+1)] = 1
        self.assertEqual(observation(x,ids).sum().item(),2)


if __name__ == "__main__":
    unittest.main()
