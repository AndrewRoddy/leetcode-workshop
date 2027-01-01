import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.minPathSum([[1, 3, 1], [1, 5, 1], [4, 2, 1]]) == 7
    assert test.minPathSum([[1, 2, 3], [4, 5, 6]]) == 12


def test_edges():
    test = Solution()
    assert test.minPathSum([[5]]) == 5
    assert test.minPathSum([[1, 2, 3]]) == 6  # One row
    assert test.minPathSum([[1], [2], [3]]) == 6  # One column
    assert test.minPathSum([[1, 1, 9], [9, 1, 9], [9, 1, 1]]) == 5


def test_more_edges():
    test = Solution()
    assert test.minPathSum([[1, 2, 1], [1, 9, 1], [1, 9, 1]]) == 6  # Down looks better at first
    assert test.minPathSum([[0, 0], [0, 0]]) == 0
    assert test.minPathSum([[1, 2], [1, 1]]) == 3


def test_biggest():
    test = Solution()
    # 200 by 200, the most LeetCode allows. Too slow without saving earlier answers
    grid = [[1] * 200 for _ in range(200)]
    assert test.minPathSum(grid) == 399
