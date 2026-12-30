from main import Solution


def test_examples():
    test = Solution()
    assert test.maxSumAfterPartitioning([1, 15, 7, 9, 2, 5, 10], 3) == 84
    assert test.maxSumAfterPartitioning([1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4) == 83
    assert test.maxSumAfterPartitioning([1], 1) == 1


def test_edges():
    test = Solution()
    assert test.maxSumAfterPartitioning([3, 1, 2], 1) == 6  # Nothing can change
    assert test.maxSumAfterPartitioning([1, 2, 9], 3) == 27  # One section
    assert test.maxSumAfterPartitioning([0, 0], 2) == 0
