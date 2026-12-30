from main import Solution


def test_examples():
    test = Solution()
    assert test.waysToMakeFair([2, 1, 6, 4]) == 1
    assert test.waysToMakeFair([1, 1, 1]) == 3
    assert test.waysToMakeFair([1, 2, 3]) == 0


def test_edges():
    test = Solution()
    assert test.waysToMakeFair([5]) == 1  # An empty array is fair
    assert test.waysToMakeFair([3, 4]) == 0
    assert test.waysToMakeFair([4, 1, 1, 2, 5, 1, 5, 4]) == 2
