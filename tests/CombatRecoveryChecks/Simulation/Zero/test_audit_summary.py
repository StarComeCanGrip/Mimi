import unittest
from audit_summary import compare


def replay(recorded=104):
    def board(hp):
        return dict(Mine=[dict(Index=1, Hp=hp, Shield=0)], Rival=[], Weather=0, WeatherLeft=0)
    return dict(line=dict(i=1, Round=2, replace=False, a=1, b=1, recordedFirst=None),
                actual=board(recorded),
                result=dict(lo=dict(after=board(100)), mid=dict(after=board(90)),
                            hi=dict(after=board(80)), powerTolerance=.05,
                            hpToleranceBranches=[dict(Mine={"1": 105}, Rival={})]))


class ReplayBounds(unittest.TestCase):
    def test_raw_trace_and_strict_mode(self):
        row = replay()
        item = compare(row, 2)
        self.assertEqual(item["raw_hp_outside"]["Mine1"]["high"], 100)
        self.assertNotIn("hp", item["differences"])
        self.assertIn("hp", compare(row, 2, strict_power=True)["differences"])
        self.assertIn("hp", compare(replay(108), 2)["differences"])

    def test_old_replay_replacement_and_fixed_damage(self):
        row = replay()
        row["line"]["replace"] = True
        self.assertIn("hp", compare(row, 2)["differences"])
        row["line"]["replace"] = False
        row["result"]["hpToleranceBranches"][0]["Mine"]["1"] = 100
        self.assertIn("hp", compare(row, 2)["differences"])
        del row["result"]["hpToleranceBranches"]
        self.assertIn("hp", compare(row, 2)["differences"])

    def test_shield_and_knockout_stay_independent(self):
        row = replay(0)
        row["actual"]["Mine"][0]["Shield"] = 1
        row["result"]["hpToleranceBranches"][0]["Mine"]["1"] = 0
        self.assertEqual(set(compare(row, 2)["differences"]), {"knockout", "Shield"})
