from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.isSameTree(make_tree([1, 2, 3]), make_tree([1, 2, 3])) is True
    assert test.isSameTree(make_tree([1, 2]), make_tree([1, None, 2])) is False
    assert test.isSameTree(make_tree([1, 2, 1]), make_tree([1, 1, 2])) is False


def test_edges():
    test = Solution()
    assert test.isSameTree(make_tree([]), make_tree([])) is True
    assert test.isSameTree(make_tree([]), make_tree([0])) is False
    assert test.isSameTree(make_tree([1]), make_tree([1, 2])) is False
    assert test.isSameTree(make_tree([1, 2, 3, None, 4]), make_tree([1, 2, 3, None, 5])) is False  # Only the last node differs
