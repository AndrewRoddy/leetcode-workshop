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


def test_more_edges():
    test = Solution()
    assert test.isSameTree(make_tree([1, 2, None, 3]), make_tree([1, 2, None, None, 3])) is False  # Same values, but the 3 is on the other side


def test_biggest():
    test = Solution()
    # 100 nodes in one long chain, the most LeetCode allows
    values1 = [0]
    for i in range(1, 100):
        values1 += [None, i]
    values2 = [0]
    for i in range(1, 100):
        values2 += [None, i]
    assert test.isSameTree(make_tree(values1), make_tree(values2)) is True


def test_mirrored():
    test = Solution()
    # The same values, but on opposite sides
    values1 = [0]
    for i in range(1, 100):
        values1 += [i, None]
    values2 = [0]
    for i in range(1, 100):
        values2 += [None, i]
    assert test.isSameTree(make_tree(values1), make_tree(values2)) is False
