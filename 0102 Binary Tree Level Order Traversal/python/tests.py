import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.levelOrder(make_tree([3, 9, 20, None, None, 15, 7])) == [[3], [9, 20], [15, 7]]
    assert test.levelOrder(make_tree([1])) == [[1]]
    assert test.levelOrder(make_tree([])) == []


def test_edges():
    test = Solution()
    assert test.levelOrder(make_tree([1, 2, 3, 4, None, None, 5])) == [[1], [2, 3], [4, 5]]  # 4 and 5 have different parents
    assert test.levelOrder(make_tree([1, None, 2, None, 3])) == [[1], [2], [3]]


def test_more_edges():
    test = Solution()
    assert test.levelOrder(make_tree([1, 2, 3, 4, 5, 6, 7])) == [[1], [2, 3], [4, 5, 6, 7]]
    assert test.levelOrder(make_tree([0, -1, None, None, 2])) == [[0], [-1], [2]]


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, i]
    expected = [[i] for i in range(1000)]
    assert test.levelOrder(make_tree(values)) == expected
