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


def test_more_edges():
    test = Solution()
    assert test.waysToMakeFair([1, 1]) == 0
    assert test.waysToMakeFair([2, 2, 2, 2, 2]) == 5
    assert test.waysToMakeFair([1, 2, 1, 2, 1]) == 1
    assert test.waysToMakeFair([6, 1, 7, 4, 1]) == 0


def test_biggest():
    test = Solution()
    # Almost 100,000 numbers, the most LeetCode allows. Any one of them can go
    # Adding everything up again for each one takes billions of steps
    nums = [5 for i in range(99999)]
    assert test.waysToMakeFair(nums) == 99999
