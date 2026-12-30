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
