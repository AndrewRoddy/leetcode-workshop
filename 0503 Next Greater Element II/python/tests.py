from main import Solution


def test_examples():
    test = Solution()
    assert test.nextGreaterElements([1, 2, 1]) == [2, -1, 2]
    assert test.nextGreaterElements([1, 2, 3, 4, 3]) == [2, 3, 4, -1, 4]


def test_edges():
    test = Solution()
    assert test.nextGreaterElements([5]) == [-1]
    assert test.nextGreaterElements([3, 3, 3]) == [-1, -1, -1]
    assert test.nextGreaterElements([5, 4, 3, 2, 1]) == [-1, 5, 5, 5, 5]
    assert test.nextGreaterElements([-2, -1]) == [-1, -1]  # The first answer really is the number -1


def test_more_edges():
    test = Solution()
    assert test.nextGreaterElements([1, 2, 3, 2, 1]) == [2, 3, -1, 3, 2]
    assert test.nextGreaterElements([3, 8, 4, 1, 2]) == [8, -1, 8, 2, 3]  # The 2 wraps around to the 3
    assert test.nextGreaterElements([1000000000, -1000000000]) == [-1, 1000000000]


def test_biggest():
    test = Solution()
    # 10,000 numbers, the most LeetCode allows. All but the first wrap around
    nums = [10000 - i for i in range(10000)]
    expected = [-1 if i == 0 else 10000 for i in range(10000)]
    assert test.nextGreaterElements(nums) == expected
