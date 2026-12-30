from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.leafSimilar(make_tree([3, 5, 1, 6, 2, 9, 8, None, None, 7, 4]), make_tree([3, 5, 1, 6, 7, 4, 2, None, None, None, None, None, None, 9, 8])) is True
    assert test.leafSimilar(make_tree([1, 2, 3]), make_tree([1, 3, 2])) is False


def test_edges():
    test = Solution()
    assert test.leafSimilar(make_tree([1]), make_tree([1])) is True
    assert test.leafSimilar(make_tree([1]), make_tree([2])) is False
    assert test.leafSimilar(make_tree([1, 2]), make_tree([5, None, 2])) is True  # Different shapes, same leaf
    assert test.leafSimilar(make_tree([1, 2, 3]), make_tree([1, 2])) is False  # One has an extra leaf
