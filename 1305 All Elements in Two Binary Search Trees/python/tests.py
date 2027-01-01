import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.getAllElements(make_tree([2, 1, 4]), make_tree([1, 0, 3])) == [0, 1, 1, 2, 3, 4]
    assert test.getAllElements(make_tree([1, None, 8]), make_tree([8, 1])) == [1, 1, 8, 8]


def test_edges():
    test = Solution()
    assert test.getAllElements(make_tree([]), make_tree([])) == []
    assert test.getAllElements(make_tree([]), make_tree([5, 1, 7])) == [1, 5, 7]
    assert test.getAllElements(make_tree([0, -10, 10]), make_tree([])) == [-10, 0, 10]
    assert test.getAllElements(make_tree([2, 1, 3]), make_tree([5, 4, 6])) == [1, 2, 3, 4, 5, 6]


def test_more_edges():
    test = Solution()
    assert test.getAllElements(make_tree([0]), make_tree([0])) == [0, 0]  # The same number in both
    assert test.getAllElements(make_tree([5, 1, 9]), make_tree([6, 2, 7])) == [1, 2, 5, 6, 7, 9]


def test_long_chains():
    test = Solution()
    # 1000 nodes each. One has the even numbers, the other has the odd ones
    values1 = [0]
    for i in range(1, 1000):
        values1 += [None, i * 2]
    values2 = [1]
    for i in range(1, 1000):
        values2 += [None, i * 2 + 1]
    expected = list(range(2000))
    assert test.getAllElements(make_tree(values1), make_tree(values2)) == expected
