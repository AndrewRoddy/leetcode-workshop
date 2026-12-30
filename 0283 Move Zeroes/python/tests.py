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
