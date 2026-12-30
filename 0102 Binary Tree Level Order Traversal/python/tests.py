from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.levelOrder(make_tree([3, 9, 20, None, None, 15, 7])) == [[3], [9, 20], [15, 7]]
    assert test.levelOrder(make_tree([1])) == [[1]]
    assert test.levelOrder(make_tree([])) == []


def test_edges():
    test = Solution()
    assert test.levelOrder(make_tree([1, 2, 3, 4, None, None, 5])) == [[1], [2, 3], [4, 5]]  # 4 and 5 have different parents
    assert test.levelOrder(make_tree([1, None, 2, None, 3])) == [[1], [2], [3]]
