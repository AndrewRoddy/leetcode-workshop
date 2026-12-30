from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.findTarget(make_tree([5, 3, 6, 2, 4, None, 7]), 9) is True
    assert test.findTarget(make_tree([5, 3, 6, 2, 4, None, 7]), 28) is False


def test_edges():
    test = Solution()
    assert test.findTarget(make_tree([1]), 2) is False  # Can't use the 1 twice
    assert test.findTarget(make_tree([2, 1, 3]), 4) is True
    assert test.findTarget(make_tree([2, 1, 3]), 6) is False
    assert test.findTarget(make_tree([0, -2, 3]), 1) is True
