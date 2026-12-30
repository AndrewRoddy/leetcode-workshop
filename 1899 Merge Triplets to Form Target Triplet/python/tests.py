from main import Solution


def test_examples():
    test = Solution()
    assert test.mergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]) is True
    assert test.mergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]) is False
    assert test.mergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]) is True


def test_edges():
    test = Solution()
    assert test.mergeTriplets([[1, 2, 3]], [1, 2, 3]) is True  # Already there
    assert test.mergeTriplets([[1, 2, 3]], [3, 2, 1]) is False
    assert test.mergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5]) is False  # The only 5 in front comes with a 9
