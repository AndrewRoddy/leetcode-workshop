from main import Solution


def test_examples():
    test = Solution()
    assert test.makeConnected(4, [[0, 1], [0, 2], [1, 2]]) == 1
    assert test.makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3]]) == 2
    assert test.makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2]]) == -1


def test_edges():
    test = Solution()
    assert test.makeConnected(2, [[0, 1]]) == 0  # Already connected
    assert test.makeConnected(5, [[0, 1], [0, 2], [3, 4], [2, 3]]) == 0
    assert test.makeConnected(3, [[0, 1]]) == -1
