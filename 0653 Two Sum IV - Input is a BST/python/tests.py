import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.findTarget(make_tree([5, 3, 6, 2, 4, None, 7]), 9) is True
    assert test.findTarget(make_tree([5, 3, 6, 2, 4, None, 7]), 28) is False


def test_edges():
    test = Solution()
    assert test.findTarget(make_tree([1]), 2) is False  # Can't use the 1 twice
    assert test.findTarget(make_tree([2, 1, 3]), 4) is True
    assert test.findTarget(make_tree([2, 1, 3]), 6) is False
    assert test.findTarget(make_tree([0, -2, 3]), 1) is True


def test_more_edges():
    test = Solution()
    assert test.findTarget(make_tree([5, 3, 8, 2, 4]), 6) is True  # Both are on the left side
    assert test.findTarget(make_tree([5, 3, 8, 2, 4]), 16) is False  # Can't use the 8 twice
    assert test.findTarget(make_tree([0, -3, 4, -5, -1]), -6) is True


def test_long_chain():
    test = Solution()
    # 998 + 999 works, but there is only one 999
    values = [0]
    for i in range(1, 1000):
        values += [None, i]
    assert test.findTarget(make_tree(values), 1997) is True


def test_long_chain_no_match():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, i]
    assert test.findTarget(make_tree(values), 1998) is False
