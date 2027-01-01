import sys

from main import Solution
from tree import make_tree, tree_values

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert tree_values(test.convertBST(make_tree([4, 1, 6, 0, 2, 5, 7, None, None, None, 3, None, None, None, 8]))) == [30, 36, 21, 36, 35, 26, 15, None, None, None, 33, None, None, None, 8]
    assert tree_values(test.convertBST(make_tree([0, None, 1]))) == [1, None, 1]


def test_edges():
    test = Solution()
    assert tree_values(test.convertBST(make_tree([]))) == []
    assert tree_values(test.convertBST(make_tree([3, 2, 4, 1]))) == [7, 9, 4, 10]
    assert tree_values(test.convertBST(make_tree([-1, -3, 2]))) == [1, -2, 2]  # Negative numbers


def test_more_edges():
    test = Solution()
    assert tree_values(test.convertBST(make_tree([2, 0, 3, None, 1]))) == [5, 6, 3, None, 6]


def test_long_chain():
    test = Solution()
    values = [1]
    for i in range(1, 1000):
        values += [None, i + 1]
    expected = [500500]
    for i in range(1, 1000):
        expected += [None, (1001000 - i * (i + 1)) // 2]
    assert tree_values(test.convertBST(make_tree(values))) == expected
