from linked_list import list_values, make_list
from main import Solution


def test_examples():
    test = Solution()
    assert list_values(test.mergeTwoLists(make_list([1, 2, 4]), make_list([1, 3, 4]))) == [1, 1, 2, 3, 4, 4]
    assert list_values(test.mergeTwoLists(make_list([]), make_list([]))) == []
    assert list_values(test.mergeTwoLists(make_list([]), make_list([0]))) == [0]


def test_edges():
    test = Solution()
    assert list_values(test.mergeTwoLists(make_list([5]), make_list([]))) == [5]
    assert list_values(test.mergeTwoLists(make_list([1, 2, 3]), make_list([4, 5, 6]))) == [1, 2, 3, 4, 5, 6]
    assert list_values(test.mergeTwoLists(make_list([4, 5]), make_list([-3, 1]))) == [-3, 1, 4, 5]
    assert list_values(test.mergeTwoLists(make_list([2, 2]), make_list([2]))) == [2, 2, 2]


def test_more_edges():
    test = Solution()
    assert list_values(test.mergeTwoLists(make_list([-5]), make_list([1, 2, 4]))) == [-5, 1, 2, 4]
    assert list_values(test.mergeTwoLists(make_list([1, 1, 5]), make_list([2, 3]))) == [1, 1, 2, 3, 5]


def test_biggest():
    test = Solution()
    # 50 nodes each, the most LeetCode allows. They take turns
    values1 = [i * 2 - 50 for i in range(50)]
    values2 = [i * 2 - 49 for i in range(50)]
    expected = [i - 50 for i in range(100)]
    assert list_values(test.mergeTwoLists(make_list(values1), make_list(values2))) == expected
