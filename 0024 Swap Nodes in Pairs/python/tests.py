from linked_list import list_values, make_list
from main import Solution


def test_examples():
    test = Solution()
    assert list_values(test.swapPairs(make_list([1, 2, 3, 4]))) == [2, 1, 4, 3]
    assert list_values(test.swapPairs(make_list([]))) == []
    assert list_values(test.swapPairs(make_list([1]))) == [1]
    assert list_values(test.swapPairs(make_list([1, 2, 3]))) == [2, 1, 3]


def test_edges():
    test = Solution()
    assert list_values(test.swapPairs(make_list([1, 2]))) == [2, 1]
    assert list_values(test.swapPairs(make_list([5, 5, 6, 7, 8, 9]))) == [5, 5, 7, 6, 9, 8]
