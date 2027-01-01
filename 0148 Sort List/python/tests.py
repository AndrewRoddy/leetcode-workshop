from linked_list import list_values, make_list
from main import Solution


def test_examples():
    test = Solution()
    assert list_values(test.sortList(make_list([4, 2, 1, 3]))) == [1, 2, 3, 4]
    assert list_values(test.sortList(make_list([-1, 5, 3, 4, 0]))) == [-1, 0, 3, 4, 5]
    assert list_values(test.sortList(make_list([]))) == []


def test_edges():
    test = Solution()
    assert list_values(test.sortList(make_list([1]))) == [1]
    assert list_values(test.sortList(make_list([2, 1]))) == [1, 2]
    assert list_values(test.sortList(make_list([3, 1, 3, 1, 2]))) == [1, 1, 2, 3, 3]  # Repeats
    assert list_values(test.sortList(make_list([5, 4, 3, 2, 1]))) == [1, 2, 3, 4, 5]


def test_more_edges():
    test = Solution()
    assert list_values(test.sortList(make_list([0, -1, 0, -2]))) == [-2, -1, 0, 0]
    assert list_values(test.sortList(make_list([1, 2, 3]))) == [1, 2, 3]  # Already sorted


def test_biggest():
    test = Solution()
    # 50,000 nodes, the most LeetCode allows, in the opposite order
    # Comparing every pair takes over a billion steps
    values = [50000 - i for i in range(50000)]
    expected = [i + 1 for i in range(50000)]
    assert list_values(test.sortList(make_list(values))) == expected


def test_biggest_repeats():
    test = Solution()
    # Only five different numbers
    values = [i % 5 for i in range(50000)]
    expected = [i // 10000 for i in range(50000)]
    assert list_values(test.sortList(make_list(values))) == expected
