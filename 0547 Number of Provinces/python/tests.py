from main import Solution


def test_examples():
    test = Solution()
    assert test.findCircleNum([[1, 1, 0], [1, 1, 0], [0, 0, 1]]) == 2
    assert test.findCircleNum([[1, 0, 0], [0, 1, 0], [0, 0, 1]]) == 3


def test_edges():
    test = Solution()
    assert test.findCircleNum([[1]]) == 1
    assert test.findCircleNum([[1, 0, 0, 1], [0, 1, 1, 0], [0, 1, 1, 1], [1, 0, 1, 1]]) == 1  # 0 reaches 1 through 3 and 2
    assert test.findCircleNum([[1, 1], [1, 1]]) == 1


def test_more_edges():
    test = Solution()
    assert test.findCircleNum([[1, 0, 1], [0, 1, 0], [1, 0, 1]]) == 2
    assert test.findCircleNum([[1, 1, 0, 0], [1, 1, 0, 0], [0, 0, 1, 1], [0, 0, 1, 1]]) == 2


def test_biggest():
    test = Solution()
    # 200 cities, the most LeetCode allows. None are connected
    isConnected = [[1 if row == column else 0 for column in range(200)] for row in range(200)]
    assert test.findCircleNum(isConnected) == 200


def test_biggest_line():
    test = Solution()
    # Each city is only connected to the ones next to it
    isConnected = [[1 if row - column < 2 and column - row < 2 else 0 for column in range(200)] for row in range(200)]
    assert test.findCircleNum(isConnected) == 1
