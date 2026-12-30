from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.sumNumbers(make_tree([1, 2, 3])) == 25
    assert test.sumNumbers(make_tree([4, 9, 0, 5, 1])) == 1026


def test_edges():
    test = Solution()
    assert test.sumNumbers(make_tree([0])) == 0
    assert test.sumNumbers(make_tree([7])) == 7
    assert test.sumNumbers(make_tree([0, 1])) == 1  # Starts with a 0
    assert test.sumNumbers(make_tree([1, 2, None, 3, None, 4])) == 1234
