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
