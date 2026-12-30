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
