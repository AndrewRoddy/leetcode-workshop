from main import Solution


def is_valid(nums, target):
    """The answer can be in any order, so check the indexes instead of comparing exactly"""
    out = Solution().twoSum(list(nums), target)
    return (
        len(out) == 2
        and out[0] != out[1]
        and all(0 <= i < len(nums) for i in out)
        and nums[out[0]] + nums[out[1]] == target
    )


def test_examples():
    assert is_valid([2, 7, 11, 15], 9)
    assert is_valid([3, 2, 4], 6)  # Can't use the 3 twice
    assert is_valid([3, 3], 6)


def test_negatives_and_zeros():
    assert is_valid([-1, -2, -3, -4, -5], -8)
    assert is_valid([0, 4, 3, 0], 0)


def test_more_edges():
    assert is_valid([1000000000, 3, -1000000000, 5], 0)
    assert is_valid([5, 1, 2, 5], 10)  # The same number at both ends


def test_biggest():
    # 10,000 numbers, the most LeetCode allows. Only the last two work
    nums = [i * 2 for i in range(10000)]
    assert is_valid(nums, 39994)
