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


def test_more_edges():
    test = Solution()
    assert test.rightSideView(make_tree([1, 2, 3, None, 5, None, None, 6])) == [1, 3, 5, 6]  # The left side goes deeper
    assert test.rightSideView(make_tree([1, 2, None, None, 3])) == [1, 2, 3]


def test_biggest():
    test = Solution()
    # 100 nodes going down the left side, the most LeetCode allows
    values = [0]
    for i in range(1, 100):
        values += [i, None]
    expected = list(range(100))
    assert test.rightSideView(make_tree(values)) == expected
