from main import Solution
from tree import make_tree


def in_order(groups):
    """Each group can be in any order, so sort before comparing"""
    return [sorted(group) for group in groups]


def test_examples():
    test = Solution()
    assert in_order(test.findLeaves(make_tree([1, 2, 3, 4, 5]))) == in_order([[4, 5, 3], [2], [1]])
    assert in_order(test.findLeaves(make_tree([1]))) == in_order([[1]])


def test_edges():
    test = Solution()
    assert in_order(test.findLeaves(make_tree([1, 2, None, 3]))) == in_order([[3], [2], [1]])
    assert in_order(test.findLeaves(make_tree([1, 2, 3]))) == in_order([[2, 3], [1]])
    assert in_order(test.findLeaves(make_tree([1, 2, 3, None, 4, None, None, 5]))) == in_order([[5, 3], [4], [2], [1]])
