from main import Solution
from tree import make_tree, tree_values


def test_examples():
    test = Solution()
    assert tree_values(test.bstToGst(make_tree([4, 1, 6, 0, 2, 5, 7, None, None, None, 3, None, None, None, 8]))) == [30, 36, 21, 36, 35, 26, 15, None, None, None, 33, None, None, None, 8]
    assert tree_values(test.bstToGst(make_tree([0, None, 1]))) == [1, None, 1]


def test_edges():
    test = Solution()
    assert tree_values(test.bstToGst(make_tree([5]))) == [5]
    assert tree_values(test.bstToGst(make_tree([2, 1, 3]))) == [5, 6, 3]
    assert tree_values(test.bstToGst(make_tree([3, 2, None, 1]))) == [3, 5, None, 6]


def test_more_edges():
    test = Solution()
    assert tree_values(test.bstToGst(make_tree([3, 2, None, 1]))) == [3, 5, None, 6]  # Only left sides
    assert tree_values(test.bstToGst(make_tree([2, 0, 3, None, 1]))) == [5, 6, 3, None, 6]


def test_biggest():
    test = Solution()
    # 100 nodes in one long chain, the most LeetCode allows
    values = [1]
    for i in range(1, 100):
        values += [None, i + 1]
    expected = [5050]
    for i in range(1, 100):
        expected += [None, (10100 - i * (i + 1)) // 2]
    assert tree_values(test.bstToGst(make_tree(values))) == expected
