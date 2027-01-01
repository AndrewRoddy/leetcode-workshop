from main import Solution


def test_examples():
    test = Solution()
    assert test.maxIceCream([1, 3, 2, 4, 1], 7) == 4
    assert test.maxIceCream([10, 6, 8, 7, 7, 8], 5) == 0
    assert test.maxIceCream([1, 6, 3, 1, 2, 5], 20) == 6


def test_edges():
    test = Solution()
    assert test.maxIceCream([5], 5) == 1
    assert test.maxIceCream([5, 1], 5) == 1
    assert test.maxIceCream([100000, 100000, 100000], 250000) == 2


def test_more_edges():
    test = Solution()
    assert test.maxIceCream([3, 3, 3], 8) == 2
    assert test.maxIceCream([1, 1, 1, 1], 10) == 4  # Coins left over


def test_biggest():
    test = Solution()
    # 100,000 bars, the most LeetCode allows, from most to least expensive
    # 1 + 2 + ... + 14141 is exactly 99991011
    costs = [100000 - i for i in range(100000)]
    assert test.maxIceCream(costs, 99991011) == 14141


def test_one_coin_short():
    test = Solution()
    costs = [100000 - i for i in range(100000)]
    assert test.maxIceCream(costs, 99991010) == 14140
