import copy
import unittest

from lineup_audit import independent_starts


class LoadoutPairTest(unittest.TestCase):
    def setUp(self):
        team = [dict(Id=i, Talent=1, Moves=[11,12,13,14]) for i in range(12)]
        base = dict(i=0, seed=72, a=team[:6], b=team[6:])
        alt = copy.deepcopy(base)
        alt["i"] = 1
        alt["b"][2]["Moves"][-1] = 15
        self.meta = dict(backend="cuda", ordinaryOnly=True, starts=[base,alt], pairedWith={"1":0})

    def test_controlled_change(self):
        base, alt = self.meta["starts"]
        self.assertEqual(independent_starts(self.meta, training=True), [base])
        self.assertEqual(len(self.meta["starts"]), 2)
        alt["b"][2].update(Moves=[11,12,13,14],Talent=2)
        self.assertEqual(independent_starts(self.meta, training=True), [base])
        with self.assertRaises(ValueError):
            independent_starts(self.meta)

    def test_reject_other_changes(self):
        for mutate in (
            lambda m: m["starts"][1].update(seed=73),
            lambda m: m["starts"][1]["a"][0].update(Id=33),
            lambda m: m["starts"][1]["a"][0].update(Talent=2),
            lambda m: m["starts"][1]["b"][2].update(Moves=[11,12,13,14]),
            lambda m: m["pairedWith"].update({"5":4}),
            lambda m: m["pairedWith"].update({"1":1}),
        ):
            meta = copy.deepcopy(self.meta)
            mutate(meta)
            with self.assertRaises(ValueError):
                independent_starts(meta, training=True)

    def test_unpaired_legacy_data(self):
        del self.meta["pairedWith"]
        self.assertEqual(independent_starts(self.meta), self.meta["starts"])
