import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.findBottomLeftValue(make_tree([2, 1, 3])) == 1
    assert test.findBottomLeftValue(make_tree([1, 2, 3, 4, None, 5, 6, None, None, 7])) == 7


def test_edges():
    test = Solution()
    assert test.findBottomLeftValue(make_tree([-1])) == -1
    assert test.findBottomLeftValue(make_tree([1, None, 2])) == 2  # Only a right side
    assert test.findBottomLeftValue(make_tree([1, 2, 3, None, 4, 5])) == 4


def test_more_edges():
    test = Solution()
    assert test.findBottomLeftValue(make_tree([1, 2, 3, 4, None, None, 5, None, None, 6])) == 6  # The deepest is on the right side
    assert test.findBottomLeftValue(make_tree([5, 4, 6, 3, None, None, 7])) == 3
    assert test.findBottomLeftValue(make_tree([0, None, -1])) == -1


def test_big():
    test = Solution()
    # A full tree with 13 levels
    values = list(range(8191))
    assert test.findBottomLeftValue(make_tree(values)) == 4095


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, i]
    assert test.findBottomLeftValue(make_tree(values)) == 999
