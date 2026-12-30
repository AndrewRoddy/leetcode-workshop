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
