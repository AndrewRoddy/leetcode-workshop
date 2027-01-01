import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def inorder(root):
    return inorder(root.left) + [root.val] + inorder(root.right) if root else []


def height(root):
    """Returns the height, or -1 if any node is unbalanced"""
    if not root:
        return 0
    left, right = height(root.left), height(root.right)
    if left < 0 or right < 0 or abs(left - right) > 1:
        return -1
    return 1 + max(left, right)


def is_valid(root, expected):
    """Any balanced tree works, as long as it has the right values in order"""
    return inorder(root) == expected and height(root) >= 0


def test_examples():
    test = Solution()
    assert is_valid(test.balanceBST(make_tree([1, None, 2, None, 3, None, 4])), [1, 2, 3, 4])
    assert is_valid(test.balanceBST(make_tree([2, 1, 3])), [1, 2, 3])


def test_edges():
    test = Solution()
    assert is_valid(test.balanceBST(make_tree([1])), [1])
    assert is_valid(test.balanceBST(make_tree([5, 4, None, 3, None, 2, None, 1])), [1, 2, 3, 4, 5])
    assert is_valid(test.balanceBST(make_tree([1, None, 7, 2, None, None, 6, 3, None, None, 5, 4])), [1, 2, 3, 4, 5, 6, 7])  # Zigzags down


def test_more_edges():
    test = Solution()
    assert is_valid(test.balanceBST(make_tree([4, 3, None, 2, None, 1])), [1, 2, 3, 4])


def test_long_chain():
    test = Solution()
    values = [1]
    for i in range(1, 1000):
        values += [None, i + 1]
    expected = [i + 1 for i in range(1000)]
    assert is_valid(test.balanceBST(make_tree(values)), expected)


def test_long_chain_left():
    test = Solution()
    values = [1000]
    for i in range(1, 1000):
        values += [1000 - i, None]
    expected = [i + 1 for i in range(1000)]
    assert is_valid(test.balanceBST(make_tree(values)), expected)
