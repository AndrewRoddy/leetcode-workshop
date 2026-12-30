from main import Solution
from tree import make_tree, tree_values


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
