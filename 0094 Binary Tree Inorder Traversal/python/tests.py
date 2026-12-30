from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.inorderTraversal(make_tree([1, None, 2, 3])) == [1, 3, 2]
    assert test.inorderTraversal(make_tree([])) == []
    assert test.inorderTraversal(make_tree([1])) == [1]


def test_edges():
    test = Solution()
    assert test.inorderTraversal(make_tree([4, 2, 6, 1, 3, 5, 7])) == [1, 2, 3, 4, 5, 6, 7]  # A search tree comes out sorted
    assert test.inorderTraversal(make_tree([3, 2, None, 1])) == [1, 2, 3]
    assert test.inorderTraversal(make_tree([1, 1, 1])) == [1, 1, 1]
