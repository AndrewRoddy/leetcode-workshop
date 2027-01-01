import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.largestValues(make_tree([1, 3, 2, 5, 3, None, 9])) == [1, 3, 9]
    assert test.largestValues(make_tree([1, 2, 3])) == [1, 3]


def test_edges():
    test = Solution()
    assert test.largestValues(make_tree([])) == []
    assert test.largestValues(make_tree([-5])) == [-5]
    assert test.largestValues(make_tree([0, -3, -1])) == [0, -1]  # A row of negatives


def test_more_edges():
    test = Solution()
    assert test.largestValues(make_tree([-2147483648])) == [-2147483648]  # The smallest number allowed
    assert test.largestValues(make_tree([5, 4, 6, 9, None, None, 1])) == [5, 6, 9]
    assert test.largestValues(make_tree([1, -9, -8, -7, -6])) == [1, -8, -6]


def test_big():
    test = Solution()
    # A full tree with 13 levels
    values = list(range(8191))
    assert test.largestValues(make_tree(values)) == [0, 2, 6, 14, 30, 62, 126, 254, 510, 1022, 2046, 4094, 8190]


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, 0 - i]
    expected = [0 - i for i in range(1000)]
    assert test.largestValues(make_tree(values)) == expected
