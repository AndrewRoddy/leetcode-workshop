import sys

from main import Solution
from tree import make_tree, tree_values

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert tree_values(test.removeLeafNodes(make_tree([1, 2, 3, 2, None, 2, 4]), 2)) == [1, None, 3, None, 4]
    assert tree_values(test.removeLeafNodes(make_tree([1, 3, 3, 3, 2]), 3)) == [1, 3, None, None, 2]
    assert tree_values(test.removeLeafNodes(make_tree([1, 2, None, 2, None, 2]), 2)) == [1]


def test_edges():
    test = Solution()
    assert tree_values(test.removeLeafNodes(make_tree([1, 1, 1]), 1)) == []  # Everything is deleted
    assert tree_values(test.removeLeafNodes(make_tree([1, 2, 3]), 1)) == [1, 2, 3]  # The 1 isn't a leaf
    assert tree_values(test.removeLeafNodes(make_tree([5]), 4)) == [5]


def test_more_edges():
    test = Solution()
    assert tree_values(test.removeLeafNodes(make_tree([1, 2, 2, 2, 2, 2, 2]), 2)) == [1]  # Both sides disappear
    assert tree_values(test.removeLeafNodes(make_tree([2, 2, 2, 2, 3]), 2)) == [2, 2, None, None, 3]  # The 3 keeps its parents


def test_long_chain():
    test = Solution()
    # Every 2 becomes a leaf once the one below it is gone
    values = [1]
    for i in range(1, 1000):
        values += [None, 1 if i == 0 else 2]
    assert tree_values(test.removeLeafNodes(make_tree(values), 2)) == [1]


def test_full_tree():
    test = Solution()
    values = [7 for i in range(1023)]
    assert tree_values(test.removeLeafNodes(make_tree(values), 7)) == []
