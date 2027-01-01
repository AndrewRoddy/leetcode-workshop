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


def test_more_edges():
    test = Solution()
    assert test.maxProfit([1, 5, 4, 9], 2) == 6  # Better to keep it than to pay the fee twice
    assert test.maxProfit([1, 4, 6, 2, 8, 3, 10, 14], 3) == 13
    assert test.maxProfit([2, 1, 4, 4, 2, 3, 2, 5, 1, 2], 1) == 4


def test_biggest():
    test = Solution()
    # 50,000 prices, the most LeetCode allows. 25,000 trades make 49,997 each
    prices = [1 if i % 2 == 0 else 49999 for i in range(50000)]
    assert test.maxProfit(prices, 1) == 1249925000


def test_biggest_climbing():
    test = Solution()
    # One trade, from the first day to the last
    prices = [i + 1 for i in range(49999)]
    assert test.maxProfit(prices, 9) == 49989
