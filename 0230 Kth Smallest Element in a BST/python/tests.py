from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.kthSmallest(make_tree([3, 1, 4, None, 2]), 1) == 1
    assert test.kthSmallest(make_tree([5, 3, 6, 2, 4, None, None, 1]), 3) == 3


def test_edges():
    test = Solution()
    assert test.kthSmallest(make_tree([7]), 1) == 7
    assert test.kthSmallest(make_tree([5, 3, 6, 2, 4, None, None, 1]), 6) == 6  # The largest
    assert test.kthSmallest(make_tree([1, None, 2, None, 3]), 2) == 2
