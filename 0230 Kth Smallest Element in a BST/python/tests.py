import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.kthSmallest(make_tree([3, 1, 4, None, 2]), 1) == 1
    assert test.kthSmallest(make_tree([5, 3, 6, 2, 4, None, None, 1]), 3) == 3


def test_edges():
    test = Solution()
    assert test.kthSmallest(make_tree([7]), 1) == 7
    assert test.kthSmallest(make_tree([5, 3, 6, 2, 4, None, None, 1]), 6) == 6  # The largest
    assert test.kthSmallest(make_tree([1, None, 2, None, 3]), 2) == 2


def test_more_edges():
    test = Solution()
    assert test.kthSmallest(make_tree([5, 3, 6, 2, 4, None, None, 1]), 4) == 4
    assert test.kthSmallest(make_tree([2, 1, 3]), 1) == 1
    assert test.kthSmallest(make_tree([2, 1, 3]), 3) == 3


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, i]
    assert test.kthSmallest(make_tree(values), 1000) == 999


def test_long_chain_left():
    test = Solution()
    values = [999]
    for i in range(1, 1000):
        values += [999 - i, None]
    assert test.kthSmallest(make_tree(values), 1) == 0
