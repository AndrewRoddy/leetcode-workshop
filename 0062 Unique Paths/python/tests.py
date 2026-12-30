from main import Solution


def test_examples():
    test = Solution()
    assert test.uniquePaths(3, 7) == 28
    assert test.uniquePaths(3, 2) == 3


def test_edges():
    test = Solution()
    assert test.uniquePaths(1, 1) == 1
    assert test.uniquePaths(1, 100) == 1  # One row
    assert test.uniquePaths(10, 10) == 48620
    assert test.uniquePaths(16, 16) == 155117520  # Too slow without saving earlier answers
