"""Fast regression tests. No generated replays or GPU required."""
import json
from pathlib import Path
import tempfile
import unittest
import hashlib
from unittest.mock import patch
import continuous

from continuous import account, batch, batch_size
from promote import series, verdict


class GateTests(unittest.TestCase):
    exact = dict(maxValue=0, maxLegalLogit=0, topChanges=0)

    def test_failed_candidate_survives_rollover(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d)
            with patch.object(continuous, "WORK", root), patch.object(continuous, "LAB", root):
                for tag in ("league_pool_test", "pool_ladder", "league_pool_reference"):
                    for suffix in (".json", ".meta.json", ".builds.json"):
                        (root/(tag+suffix)).write_text("[]")
                for games in (3072,5120):
                    data = str(games).encode()
                    (root/"roll1_1.net").write_bytes(data)
                    (root/"roll1_1.pt").write_bytes(data)
                    gate = dict(candidate=hashlib.sha256(data).hexdigest().upper(),passed=False)
                    state = dict(model="roll1_1",tested=games,trained=games,gate=gate)
                    continuous.archive_evaluation(state)
                self.assertEqual((root/"3072/candidate.net").read_bytes(), b"3072")
                self.assertEqual((root/"3072/resume.pt").read_bytes(), b"3072")
                self.assertEqual((root/"5120/candidate.net").read_bytes(), b"5120")
                self.assertFalse(continuous.read(root/"3072/result.json")["gate"]["passed"])
                self.assertTrue((root/"3072/pool_ladder.builds.json").is_file())
                state["gate"]["candidate"]="wrong"
                with self.assertRaisesRegex(ValueError,"differ"):
                    continuous.archive_evaluation(state)

    def test_cumulative_target(self):
        total = 5632
        sizes = []
        while size := batch_size(total, 20000):
            total += size
            sizes.append(size)
            self.assertLessEqual(total,20000)
        self.assertEqual(total,20000)
        self.assertEqual(sum(sizes),14368)
        self.assertEqual(sizes[-1],16)
        self.assertEqual(batch_size(total,0),256)
        self.assertEqual(batch_size(9999,20000),1)

    def test_equal_old_and_improved_new(self):
        self.assertTrue(verdict(self.exact, [1,-1], [1,-1], [1,1])["passed"])

    def test_incumbent_head_to_head(self):
        def trial(results):
            return verdict(self.exact,[1,-1],[1,-1],[1]*4,results)["passed"]
        self.assertTrue(trial([1,-1,1,-1]))
        self.assertFalse(trial([1,1,-1,-1]))
        self.assertFalse(trial([1,-1,None,-1]))

    def test_context_gate_requires_real_evidence(self):
        for rows, changed in [(0,0),(100,1)]:
            metrics = dict(self.exact,teams=dict(self.exact,rows=rows,topChanges=changed))
            self.assertFalse(verdict(metrics,[1,-1],[1,-1],[1,1])["passed"])
            metrics = dict(self.exact,teams=dict(self.exact,rows=100),
                           incumbent=dict(self.exact,rows=rows,topChanges=changed))
            self.assertFalse(verdict(metrics,[1,-1],[1,-1],[1,1])["passed"])

    def test_lost_win_even_if_total_wins_increase(self):
        for changed in (-1, None, 0):
            result = verdict(self.exact, [1,-1,-1], [changed,1,1], [1,1])
            self.assertEqual(result["lost"], [0])
            self.assertFalse(result["passed"])

    def test_double_loss_or_prediction_change(self):
        self.assertFalse(verdict(self.exact,[1],[1],[-1,-1,1,1,1,1])["passed"])
        for key in self.exact:
            self.assertFalse(verdict({**self.exact,key:1},[1],[1],[1,1])["passed"])

    def test_wrong_checkpoint_and_different_builds(self):
        with tempfile.TemporaryDirectory() as d:
            folder = Path(d)
            meta = dict(split="challenge",candidateHash="C",opponentHash="P",openings=1,nodes=96,
                        roll=100,sources=["game"])
            games = dict(stats=[dict(Seed=100,Step=-13,Source=0,Outcome=1,NetworkSide=s) for s in (1,-1)],
                         visits=96,milliseconds=0)
            for suffix, obj in [(".meta",meta),("",games),(".builds",[[1],[2]])]:
                (folder/("test"+suffix+".json")).write_text(json.dumps(obj))
            with self.assertRaisesRegex(ValueError,"wrong checkpoint"):
                series(folder,"test","X","P")
            with self.assertRaisesRegex(ValueError,"unpaired builds"):
                series(folder,"test","C","P")
            (folder/"test.builds.json").write_text("[[1],[1]]")
            self.assertEqual(series(folder,"test","C","P")[0], [1,-1])

    def test_coverage_counts_each_finished_pair_once(self):
        state = dict(trained=0,attempts=0,samples=0,batches=0)
        meta = dict(count=2,pools=[dict(mode=21,teams=[[1,2],[3,4]],pairs=4)],
                    stats=[dict(Source=21,Step=k,Outcome=v,Samples=int(v is not None))
                           for k,v in [(100,1),(200,-1),(111,None)]])
        account(state,meta)
        self.assertEqual(state["coverage"], {"21":[1,4]})
        self.assertEqual((state["trained"],state["attempts"],state["samples"]), (2,3,2))
        self.assertEqual(batch(8),batch(0))


if __name__ == "__main__":
    unittest.main()
