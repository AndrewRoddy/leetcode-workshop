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
