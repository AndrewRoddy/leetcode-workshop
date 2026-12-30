from main import Solution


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
