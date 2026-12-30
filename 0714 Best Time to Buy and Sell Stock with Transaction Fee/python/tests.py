from main import Solution


def test_examples():
    test = Solution()
    assert test.maxProfit([1, 3, 2, 8, 4, 9], 2) == 8
    assert test.maxProfit([1, 3, 7, 5, 10, 3], 3) == 6


def test_edges():
    test = Solution()
    assert test.maxProfit([5], 1) == 0
    assert test.maxProfit([9, 5, 1], 0) == 0  # Only goes down
    assert test.maxProfit([1, 3], 5) == 0  # The fee costs too much
    assert test.maxProfit([1, 2, 1, 2], 0) == 2
