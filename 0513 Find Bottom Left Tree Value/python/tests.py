from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.findBottomLeftValue(make_tree([2, 1, 3])) == 1
    assert test.findBottomLeftValue(make_tree([1, 2, 3, 4, None, 5, 6, None, None, 7])) == 7


def test_edges():
    test = Solution()
    assert test.findBottomLeftValue(make_tree([-1])) == -1
    assert test.findBottomLeftValue(make_tree([1, None, 2])) == 2  # Only a right side
    assert test.findBottomLeftValue(make_tree([1, 2, 3, None, 4, 5])) == 4
