import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.maxSumAfterPartitioning([1, 15, 7, 9, 2, 5, 10], 3) == 84
    assert test.maxSumAfterPartitioning([1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4) == 83
    assert test.maxSumAfterPartitioning([1], 1) == 1


def test_edges():
    test = Solution()
    assert test.maxSumAfterPartitioning([3, 1, 2], 1) == 6  # Nothing can change
    assert test.maxSumAfterPartitioning([1, 2, 9], 3) == 27  # One section
    assert test.maxSumAfterPartitioning([0, 0], 2) == 0


def test_more_edges():
    test = Solution()
    assert test.maxSumAfterPartitioning([10, 9, 3, 2], 2) == 30  # Two groups of two
    assert test.maxSumAfterPartitioning([9, 1, 1, 9], 3) == 36  # The big ones go at the ends of different groups


def test_biggest():
    test = Solution()
    # 500 numbers, the most LeetCode allows. Too slow without saving earlier answers
    arr = [1000 for i in range(500)]
    assert test.maxSumAfterPartitioning(arr, 10) == 500000


def test_one_section():
    test = Solution()
    # Everything becomes the last number
    arr = [i + 1 for i in range(500)]
    assert test.maxSumAfterPartitioning(arr, 500) == 250000
