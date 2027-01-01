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


def test_more_edges():
    test = Solution()
    assert in_order(test.findLeaves(make_tree([1, 2, 3, 4, 5, None, None, 6]))) == in_order([[6, 5, 3], [4], [2], [1]])  # 5 and 3 are leaves, even though 6 is further down


def test_biggest():
    test = Solution()
    # 100 nodes in one long chain, the most LeetCode allows
    values = [0]
    for i in range(1, 100):
        values += [None, i]
    expected = [[99 - i] for i in range(100)]
    assert in_order(test.findLeaves(make_tree(values))) == in_order(expected)
