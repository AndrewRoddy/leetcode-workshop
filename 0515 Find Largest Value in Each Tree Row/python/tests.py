from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.largestValues(make_tree([1, 3, 2, 5, 3, None, 9])) == [1, 3, 9]
    assert test.largestValues(make_tree([1, 2, 3])) == [1, 3]


def test_edges():
    test = Solution()
    assert test.largestValues(make_tree([])) == []
    assert test.largestValues(make_tree([-5])) == [-5]
    assert test.largestValues(make_tree([0, -3, -1])) == [0, -1]  # A row of negatives
