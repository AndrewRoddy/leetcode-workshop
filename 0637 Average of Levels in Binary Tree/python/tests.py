import pytest

from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.averageOfLevels(make_tree([3, 9, 20, None, None, 15, 7])) == pytest.approx([3.0, 14.5, 11.0])
    assert test.averageOfLevels(make_tree([3, 9, 20, 15, 7])) == pytest.approx([3.0, 14.5, 11.0])


def test_edges():
    test = Solution()
    assert test.averageOfLevels(make_tree([5])) == pytest.approx([5.0])
    assert test.averageOfLevels(make_tree([1, -1, -2])) == pytest.approx([1.0, -1.5])
    assert test.averageOfLevels(make_tree([1, 2147483647, 2147483647])) == pytest.approx([1.0, 2147483647.0])  # The sum doesn't fit in 32 bits


def test_big():
    # A full tree with 13 levels and 8191 nodes, close to LeetCode's limit of 10000
    # Each level goes from its first number to one less than double that, like 4 to 7
    test = Solution()
    averages = [(2**level + 2**(level + 1) - 1) / 2 for level in range(13)]
    assert test.averageOfLevels(make_tree(list(range(1, 8192)))) == pytest.approx(averages)

    # The biggest and smallest values allowed
    assert test.averageOfLevels(make_tree([2147483647] * 8191)) == pytest.approx([2147483647.0] * 13)
    assert test.averageOfLevels(make_tree([-2147483648] * 8191)) == pytest.approx([-2147483648.0] * 13)
