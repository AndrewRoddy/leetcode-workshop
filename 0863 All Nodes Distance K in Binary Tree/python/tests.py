from main import Solution
from tree import make_tree


def find_node(root, value):
    if not root or root.val == value:
        return root
    return find_node(root.left, value) or find_node(root.right, value)


def run(values, target, k):
    """
    target has to be a node from the tree, so this finds it by value.
    The answer can be in any order, so it is sorted too.
    """
    root = make_tree(values)
    return sorted(Solution().distanceK(root, find_node(root, target), k))


def test_examples():
    assert run([3, 5, 1, 6, 2, 0, 8, None, None, 7, 4], 5, 2) == [1, 4, 7]
    assert run([1], 1, 3) == []


def test_edges():
    assert run([3, 5, 1, 6, 2, 0, 8, None, None, 7, 4], 5, 0) == [5]  # Zero steps away is the node itself
    assert run([3, 5, 1, 6, 2, 0, 8, None, None, 7, 4], 7, 3) == [3, 6]
    assert run([0, 1, None, 3, 2], 2, 1) == [1]
    assert run([1, 2, None, 3], 1, 2) == [3]


def test_more_edges():
    assert run([1, 2, 3, 4, 5, 6, 7], 2, 3) == [6, 7]  # Up through the root and back down
    assert run([1, 2, 3, 4, 5, 6, 7], 1, 2) == [4, 5, 6, 7]
    assert run([1, 2, 3], 2, 5) == []


def test_biggest():
    # 500 nodes in one long chain, the most LeetCode allows
    values = [0]
    for i in range(1, 500):
        values += [None, i]
    assert run(values, 250, 100) == [150, 350]


def test_biggest_end_to_end():
    values = [0]
    for i in range(1, 500):
        values += [None, i]
    assert run(values, 499, 499) == [0]
