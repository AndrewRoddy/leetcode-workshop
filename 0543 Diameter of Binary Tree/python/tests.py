import sys

from main import Solution
from tree import make_tree

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.diameterOfBinaryTree(make_tree([1, 2, 3, 4, 5])) == 3
    assert test.diameterOfBinaryTree(make_tree([1, 2])) == 1


def test_edges():
    test = Solution()
    assert test.diameterOfBinaryTree(make_tree([1])) == 0
    assert test.diameterOfBinaryTree(make_tree([1, None, 2, None, 3])) == 2
    assert test.diameterOfBinaryTree(make_tree([1, 2, None, 3, 4, 5, None, None, 6, 7, None, None, 8])) == 6  # The longest path misses the root


def test_more_edges():
    test = Solution()
    assert test.diameterOfBinaryTree(make_tree([1, 2, None, 3, 4, 5, None, None, 6])) == 4  # The longest path is under the 2


def test_long_chain():
    test = Solution()
    values = [0]
    for i in range(1, 1000):
        values += [None, i % 100]
    assert test.diameterOfBinaryTree(make_tree(values)) == 999


def test_full_tree():
    test = Solution()
    # 10 levels, so the longest path goes down 9 on each side
    values = [i % 100 for i in range(1023)]
    assert test.diameterOfBinaryTree(make_tree(values)) == 18
