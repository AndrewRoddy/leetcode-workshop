from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.inorderTraversal(make_tree([1, None, 2, 3])) == [1, 3, 2]
    assert test.inorderTraversal(make_tree([1, 2, 3, 4, 5, None, 8, None, None, 6, 7, 9])) == [4, 2, 6, 5, 7, 1, 3, 9, 8]
    assert test.inorderTraversal(make_tree([])) == []
    assert test.inorderTraversal(make_tree([1])) == [1]


def test_edges():
    test = Solution()
    assert test.inorderTraversal(make_tree([4, 2, 6, 1, 3, 5, 7])) == [1, 2, 3, 4, 5, 6, 7]  # A search tree comes out sorted
    assert test.inorderTraversal(make_tree([3, 2, None, 1])) == [1, 2, 3]
    assert test.inorderTraversal(make_tree([1, 1, 1])) == [1, 1, 1]


def test_biggest():
    # 100 nodes in one long chain, the most LeetCode allows
    test = Solution()
    left, right = [100], [1]
    for i in range(1, 100):
        left += [100 - i, None]
        right += [None, i + 1]
    assert test.inorderTraversal(make_tree(left)) == list(range(1, 101))
    assert test.inorderTraversal(make_tree(right)) == list(range(1, 101))
