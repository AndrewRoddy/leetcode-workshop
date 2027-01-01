from linked_list import make_list
from main import Solution


def test_examples():
    test = Solution()
    assert test.nextLargerNodes(make_list([2, 1, 5])) == [5, 5, 0]
    assert test.nextLargerNodes(make_list([2, 7, 4, 3, 5])) == [7, 0, 5, 5, 0]


def test_edges():
    test = Solution()
    assert test.nextLargerNodes(make_list([1])) == [0]
    assert test.nextLargerNodes(make_list([3, 3, 3])) == [0, 0, 0]  # Equal is not larger
    assert test.nextLargerNodes(make_list([1, 2, 3])) == [2, 3, 0]
    assert test.nextLargerNodes(make_list([3, 2, 1])) == [0, 0, 0]


def test_more_edges():
    test = Solution()
    assert test.nextLargerNodes(make_list([1, 7, 5, 1, 9, 2, 5, 1])) == [7, 9, 9, 9, 0, 5, 0, 0]
    assert test.nextLargerNodes(make_list([5, 1, 3, 6])) == [6, 3, 6, 0]  # The 3 isn't bigger than the 5


def test_biggest():
    test = Solution()
    # 10,000 nodes, the most LeetCode allows. Only the last one is bigger than the rest
    values = [20000 if i == 9999 else 10000 - i for i in range(10000)]
    expected = [0 if i == 9999 else 20000 for i in range(10000)]
    assert test.nextLargerNodes(make_list(values)) == expected
