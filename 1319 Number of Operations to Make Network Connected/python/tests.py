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


def test_more_edges():
    test = Solution()
    assert test.makeConnected(6, [[0, 1], [0, 2], [3, 4], [3, 5], [4, 5]]) == 1  # The spare cable is in the second group
    assert test.makeConnected(5, [[0, 1], [0, 2], [1, 2]]) == -1  # One short
    assert test.makeConnected(4, [[2, 3], [1, 2], [1, 3]]) == 1  # 0 has no cables


def test_biggest():
    test = Solution()
    # 100,000 computers, the most LeetCode allows. All but the last are connected to the first
    # There are no spare cables
    connections = [[0, i + 1] for i in range(99998)]
    assert test.makeConnected(100000, connections) == -1


def test_biggest_connected():
    test = Solution()
    connections = [[0, i + 1] for i in range(99999)]
    assert test.makeConnected(100000, connections) == 0
