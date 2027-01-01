from linked_list import list_values, make_list
from main import Solution


def test_examples():
    test = Solution()
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3]), 5)] == [[1], [2], [3], [], []]
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]), 3)] == [[1, 2, 3, 4], [5, 6, 7], [8, 9, 10]]


def test_edges():
    test = Solution()
    assert [list_values(part) for part in test.splitListToParts(make_list([]), 2)] == [[], []]
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3]), 1)] == [[1, 2, 3]]
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3, 4]), 2)] == [[1, 2], [3, 4]]
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3, 4, 5]), 3)] == [[1, 2], [3, 4], [5]]


def test_more_edges():
    test = Solution()
    assert [list_values(part) for part in test.splitListToParts(make_list([5, 5]), 2)] == [[5], [5]]
    assert [list_values(part) for part in test.splitListToParts(make_list([1, 2, 3, 4, 5, 6, 7]), 3)] == [[1, 2, 3], [4, 5], [6, 7]]
    assert [list_values(part) for part in test.splitListToParts(make_list([0, 1, 2, 3, 4, 5, 6, 7]), 3)] == [[0, 1, 2], [3, 4, 5], [6, 7]]


def test_biggest():
    test = Solution()
    # 1000 nodes in 50 parts, the most LeetCode allows
    values = list(range(1000))
    expected = [[row * 20 + column for column in range(20)] for row in range(50)]
    assert [list_values(part) for part in test.splitListToParts(make_list(values), 50)] == expected
