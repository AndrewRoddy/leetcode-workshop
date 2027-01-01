from main import Solution


def test_examples():
    test = Solution()
    assert test.maxProfit([7, 1, 5, 3, 6, 4]) == 7
    assert test.maxProfit([1, 2, 3, 4, 5]) == 4
    assert test.maxProfit([7, 6, 4, 3, 1]) == 0


def test_edges():
    test = Solution()
    assert test.maxProfit([5]) == 0
    assert test.maxProfit([3, 3, 3]) == 0
    assert test.maxProfit([1, 9, 1, 9]) == 16


def test_more_edges():
    test = Solution()
    assert test.maxProfit([2, 1, 2, 0, 1]) == 2
    assert test.maxProfit([3, 3, 5, 0, 0, 3, 1, 4]) == 8
    assert test.maxProfit([1, 5, 2, 8]) == 10  # Selling in between makes more


def test_biggest():
    test = Solution()
    # 30,000 prices, the most LeetCode allows
    prices = [0 if i % 2 == 0 else 10000 for i in range(30000)]
    assert test.maxProfit(prices) == 150000000


def test_biggest_climbing():
    test = Solution()
    # Goes up by 1 every three days
    prices = [i // 3 for i in range(30000)]
    assert test.maxProfit(prices) == 9999
