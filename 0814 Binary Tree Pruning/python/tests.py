from main import Solution
from tree import make_tree, tree_values


def test_examples():
    test = Solution()
    assert tree_values(test.pruneTree(make_tree([1, None, 0, 0, 1]))) == [1, None, 0, None, 1]
    assert tree_values(test.pruneTree(make_tree([1, 0, 1, 0, 0, 0, 1]))) == [1, None, 1, None, 1]
    assert tree_values(test.pruneTree(make_tree([1, 1, 0, 1, 1, 0, 1, 0]))) == [1, 1, 0, 1, 1, None, 1]


def test_edges():
    test = Solution()
    assert tree_values(test.pruneTree(make_tree([0]))) == []  # Nothing is left
    assert tree_values(test.pruneTree(make_tree([0, 0, 0]))) == []
    assert tree_values(test.pruneTree(make_tree([1]))) == [1]
    assert tree_values(test.pruneTree(make_tree([0, None, 1]))) == [0, None, 1]
