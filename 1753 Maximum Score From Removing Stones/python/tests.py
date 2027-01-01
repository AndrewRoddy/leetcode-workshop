from main import Solution


def test_examples():
    test = Solution()
    assert test.maximumScore(2, 4, 6) == 6
    assert test.maximumScore(4, 4, 6) == 7
    assert test.maximumScore(1, 8, 8) == 8


def test_edges():
    test = Solution()
    assert test.maximumScore(1, 1, 1) == 1
    assert test.maximumScore(1, 1, 100) == 2  # One huge pile
    assert test.maximumScore(100, 1, 1) == 2
    assert test.maximumScore(100000, 100000, 100000) == 150000


def test_more_edges():
    test = Solution()
    assert test.maximumScore(3, 5, 9) == 8
    assert test.maximumScore(5, 5, 1) == 5
    assert test.maximumScore(3, 3, 2) == 4
    assert test.maximumScore(100000, 99999, 1) == 100000
