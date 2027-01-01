from main import Solution


def run(nums):
    """Returns nums after it was changed in place"""
    Solution().moveZeroes(nums)
    return nums


def test_examples():
    assert run([0, 1, 0, 3, 12]) == [1, 3, 12, 0, 0]
    assert run([0]) == [0]


def test_edges():
    assert run([1, 2, 3]) == [1, 2, 3]
    assert run([0, 0, 1]) == [1, 0, 0]
    assert run([4, 0]) == [4, 0]
    assert run([-1, 0, -2, 0, -1]) == [-1, -2, -1, 0, 0]


def test_more_edges():
    assert run([0, 0]) == [0, 0]
    assert run([0, 0, 1, 0, 0, 2]) == [1, 2, 0, 0, 0, 0]  # Several zeros in a row


def test_biggest():
    # 10,000 numbers, the most LeetCode allows. Every other one is a zero
    nums = [i if i % 2 == 1 else 0 for i in range(10000)]
    expected = [i * 2 + 1 if i < 5000 else 0 for i in range(10000)]
    assert run(nums) == expected
