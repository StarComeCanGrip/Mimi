import unittest
from fork_targets import advantages


class ForkTests(unittest.TestCase):
    def test_terminal_difference(self):
        self.assertEqual(advantages([1,-1,1,0,-1,-1,None,1],4),(.375,3,2))
        self.assertEqual(advantages([-1,1,0,1,-1,-1,1,None],4),(-.375,3,2))
        self.assertEqual(advantages([1,1,None,-1],2),(0.,1,0))

    def test_malformed_pairs(self):
        for row in [[0,1],[0,1,1,False],[0,1,1,3]]:
            with self.assertRaises(ValueError):
                advantages(row,2)
