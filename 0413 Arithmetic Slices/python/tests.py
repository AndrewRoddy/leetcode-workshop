from main import Solution


def test_examples():
    test = Solution()
    assert test.numberOfArithmeticSlices([1, 2, 3, 4]) == 3
    assert test.numberOfArithmeticSlices([1]) == 0


def test_edges():
    test = Solution()
    assert test.numberOfArithmeticSlices([1, 2]) == 0
    assert test.numberOfArithmeticSlices([7, 7, 7, 7]) == 3  # A difference of 0
    assert test.numberOfArithmeticSlices([1, 2, 3, 8, 9, 10]) == 2  # Two separate sections
    assert test.numberOfArithmeticSlices([9, 6, 3, 0, -3]) == 6
    assert test.numberOfArithmeticSlices([1, 2, 4, 8]) == 0


def test_more_edges():
    test = Solution()
    assert test.numberOfArithmeticSlices([1, 3, 5, 7, 9]) == 6
    assert test.numberOfArithmeticSlices([1, 2, 3, 5, 7]) == 2  # 3 is in both
    assert test.numberOfArithmeticSlices([1, 1, 2, 2]) == 0


def test_biggest():
    test = Solution()
    # 5000 numbers, the most LeetCode allows. All the same, so every piece of 3 or more counts
    nums = [7 for i in range(5000)]
    assert test.numberOfArithmeticSlices(nums) == 12492501
