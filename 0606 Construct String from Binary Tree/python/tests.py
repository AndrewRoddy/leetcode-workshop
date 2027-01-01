import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.tree2str(make_tree([1, 2, 3, 4])) == "1(2(4))(3)"
    assert test.tree2str(make_tree([1, 2, 3, None, 4])) == "1(2()(4))(3)"


def test_edges():
    test = Solution()
    assert test.tree2str(make_tree([5])) == "5"
    assert test.tree2str(make_tree([-1, None, -2])) == "-1()(-2)"
    assert test.tree2str(make_tree([1, 2])) == "1(2)"


def test_more_edges():
    test = Solution()
    assert test.tree2str(make_tree([0, None, 0])) == "0()(0)"  # A 0 still counts as a node
    assert test.tree2str(make_tree([1, 2, 3, 4, 5, 6, 7])) == "1(2(4)(5))(3(6)(7))"


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [0, None]
    expected = "0(" * 999 + "0" + ")" * 999
    assert test.tree2str(make_tree(values)) == expected
