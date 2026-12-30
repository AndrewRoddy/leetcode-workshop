from main import Solution
from tree import make_tree, tree_values


def test_examples():
    test = Solution()
    assert tree_values(test.convertBST(make_tree([4, 1, 6, 0, 2, 5, 7, None, None, None, 3, None, None, None, 8]))) == [30, 36, 21, 36, 35, 26, 15, None, None, None, 33, None, None, None, 8]
    assert tree_values(test.convertBST(make_tree([0, None, 1]))) == [1, None, 1]


def test_edges():
    test = Solution()
    assert tree_values(test.convertBST(make_tree([]))) == []
    assert tree_values(test.convertBST(make_tree([3, 2, 4, 1]))) == [7, 9, 4, 10]
    assert tree_values(test.convertBST(make_tree([-1, -3, 2]))) == [1, -2, 2]  # Negative numbers
