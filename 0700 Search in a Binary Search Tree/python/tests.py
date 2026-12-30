from main import Solution
from tree import make_tree, tree_values


def test_examples():
    test = Solution()
    assert tree_values(test.searchBST(make_tree([4, 2, 7, 1, 3]), 2)) == [2, 1, 3]
    assert tree_values(test.searchBST(make_tree([4, 2, 7, 1, 3]), 5)) == []


def test_edges():
    test = Solution()
    assert tree_values(test.searchBST(make_tree([1]), 1)) == [1]
    assert tree_values(test.searchBST(make_tree([1]), 2)) == []
    assert tree_values(test.searchBST(make_tree([4, 2, 7, 1, 3]), 4)) == [4, 2, 7, 1, 3]  # The root itself
    assert tree_values(test.searchBST(make_tree([10, 5, 15, None, 8, 12]), 12)) == [12]
