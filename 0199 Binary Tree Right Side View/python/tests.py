from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.rightSideView(make_tree([1, 2, 3, None, 5, None, 4])) == [1, 3, 4]
    assert test.rightSideView(make_tree([1, 2, 3, 4, None, None, None, 5])) == [1, 3, 4, 5]
    assert test.rightSideView(make_tree([1, None, 3])) == [1, 3]
    assert test.rightSideView(make_tree([])) == []


def test_edges():
    test = Solution()
    assert test.rightSideView(make_tree([1, 2])) == [1, 2]
    assert test.rightSideView(make_tree([1, 2, 3, 4, 5])) == [1, 3, 5]
