from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.getAllElements(make_tree([2, 1, 4]), make_tree([1, 0, 3])) == [0, 1, 1, 2, 3, 4]
    assert test.getAllElements(make_tree([1, None, 8]), make_tree([8, 1])) == [1, 1, 8, 8]


def test_edges():
    test = Solution()
    assert test.getAllElements(make_tree([]), make_tree([])) == []
    assert test.getAllElements(make_tree([]), make_tree([5, 1, 7])) == [1, 5, 7]
    assert test.getAllElements(make_tree([0, -10, 10]), make_tree([])) == [-10, 0, 10]
    assert test.getAllElements(make_tree([2, 1, 3]), make_tree([5, 4, 6])) == [1, 2, 3, 4, 5, 6]
