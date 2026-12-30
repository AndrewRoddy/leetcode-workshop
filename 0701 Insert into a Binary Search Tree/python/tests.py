from main import Solution
from tree import make_tree


def inorder(root):
    return inorder(root.left) + [root.val] + inorder(root.right) if root else []


def is_valid(root, expected):
    """Any tree works, as long as it has the right values in order"""
    return inorder(root) == expected


def test_examples():
    test = Solution()
    assert is_valid(test.insertIntoBST(make_tree([4, 2, 7, 1, 3]), 5), [1, 2, 3, 4, 5, 7])
    assert is_valid(test.insertIntoBST(make_tree([40, 20, 60, 10, 30, 50, 70]), 25), [10, 20, 25, 30, 40, 50, 60, 70])
    assert is_valid(test.insertIntoBST(make_tree([]), 5), [5])


def test_edges():
    test = Solution()
    assert is_valid(test.insertIntoBST(make_tree([1]), 2), [1, 2])
    assert is_valid(test.insertIntoBST(make_tree([5, 3, 8]), -4), [-4, 3, 5, 8])  # New smallest
    assert is_valid(test.insertIntoBST(make_tree([5, 3, 8]), 100), [3, 5, 8, 100])  # New largest
