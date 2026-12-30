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
