import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.maxAreaOfIsland([[1, 1, 0], [0, 1, 0], [0, 0, 1]]) == 3
    assert test.maxAreaOfIsland([[0, 0, 0, 0, 0, 0, 0, 0]]) == 0


def test_leetcode_example():
    test = Solution()
    assert test.maxAreaOfIsland([[0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0]]) == 6


def test_edges():
    test = Solution()
    assert test.maxAreaOfIsland([[1]]) == 1
    assert test.maxAreaOfIsland([[1, 1], [1, 1]]) == 4
    assert test.maxAreaOfIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]]) == 8  # A ring


def test_more_edges():
    test = Solution()
    assert test.maxAreaOfIsland([[1, 0], [0, 1]]) == 1  # Corners don't count
    assert test.maxAreaOfIsland([[1, 1, 0, 1, 1, 1]]) == 3  # The biggest isn't first
    assert test.maxAreaOfIsland([[1, 0, 1], [1, 1, 1]]) == 5


def test_biggest():
    test = Solution()
    # 50 by 50, the most LeetCode allows. All one island
    grid = [[1] * 50 for _ in range(50)]
    assert test.maxAreaOfIsland(grid) == 2500


def test_checkerboard():
    test = Solution()
    # No island is bigger than one square
    grid = [[(row + column) % 2 for column in range(50)] for row in range(50)]
    assert test.maxAreaOfIsland(grid) == 1
