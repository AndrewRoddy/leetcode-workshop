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
