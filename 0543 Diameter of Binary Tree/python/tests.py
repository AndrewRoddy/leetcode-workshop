from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.diameterOfBinaryTree(make_tree([1, 2, 3, 4, 5])) == 3
    assert test.diameterOfBinaryTree(make_tree([1, 2])) == 1


def test_edges():
    test = Solution()
    assert test.diameterOfBinaryTree(make_tree([1])) == 0
    assert test.diameterOfBinaryTree(make_tree([1, None, 2, None, 3])) == 2
    assert test.diameterOfBinaryTree(make_tree([1, 2, None, 3, 4, 5, None, None, 6, 7, None, None, 8])) == 6  # The longest path misses the root
