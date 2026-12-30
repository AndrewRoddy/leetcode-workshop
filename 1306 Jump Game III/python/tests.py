from main import Solution


def test_examples():
    test = Solution()
    assert test.canReach([4, 2, 3, 0, 3, 1, 2], 5) is True
    assert test.canReach([4, 2, 3, 0, 3, 1, 2], 0) is True
    assert test.canReach([3, 0, 2, 1, 2], 2) is False


def test_edges():
    test = Solution()
    assert test.canReach([0], 0) is True
    assert test.canReach([1, 1, 1, 1], 0) is False  # No zeros
    assert test.canReach([2, 1, 1, 0], 0) is True
