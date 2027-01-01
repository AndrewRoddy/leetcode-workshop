from main import Solution


def test_examples():
    test = Solution()
    assert test.closedIsland([[0, 0, 1, 0, 0], [0, 1, 0, 1, 0], [0, 1, 1, 1, 0]]) == 1
    assert test.closedIsland([[1, 1, 1, 1, 1, 1, 1], [1, 0, 0, 0, 0, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 1, 0, 1, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 0, 0, 0, 0, 1], [1, 1, 1, 1, 1, 1, 1]]) == 2


def test_leetcode_example():
    test = Solution()
    assert test.closedIsland([[1, 1, 1, 1, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 1, 0], [1, 0, 1, 0, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 0, 1], [1, 1, 1, 1, 1, 1, 1, 0]]) == 2


def test_edges():
    test = Solution()
    assert test.closedIsland([[0]]) == 0  # On the edge
    assert test.closedIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]]) == 1
    assert test.closedIsland([[1, 1, 1], [1, 0, 0], [1, 1, 1]]) == 0


def test_more_edges():
    test = Solution()
    assert test.closedIsland([[1, 1, 1, 1], [1, 0, 1, 1], [1, 1, 0, 1], [1, 1, 1, 1]]) == 2  # Corners don't count
    assert test.closedIsland([[1, 1, 1], [1, 1, 1]]) == 0
    assert test.closedIsland([[1, 1, 1, 1], [1, 0, 0, 1], [1, 1, 0, 1], [1, 1, 0, 1]]) == 0  # Reaches the edge further down


def test_biggest():
    test = Solution()
    # 100 by 100, the most LeetCode allows. A checkerboard, where the ones on the edge don't count
    grid = [[(row + column) % 2 for column in range(100)] for row in range(100)]
    assert test.closedIsland(grid) == 4802
