from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.preorderTraversal(make_tree([1, None, 2, 3])) == [1, 2, 3]
    assert test.preorderTraversal(make_tree([])) == []
    assert test.preorderTraversal(make_tree([1])) == [1]


def test_edges():
    test = Solution()
    assert test.preorderTraversal(make_tree([4, 2, 6, 1, 3, 5, 7])) == [4, 2, 1, 3, 6, 5, 7]
    assert test.preorderTraversal(make_tree([3, 2, None, 1])) == [3, 2, 1]
    assert test.preorderTraversal(make_tree([-1, None, -2])) == [-1, -2]
