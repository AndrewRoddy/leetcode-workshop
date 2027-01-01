import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.canReach([4, 2, 3, 0, 3, 1, 2], 5) is True
    assert test.canReach([4, 2, 3, 0, 3, 1, 2], 0) is True
    assert test.canReach([3, 0, 2, 1, 2], 2) is False


def test_edges():
    test = Solution()
    assert test.canReach([0], 0) is True
    assert test.canReach([1, 1, 1, 1], 0) is False  # No zeros
    assert test.canReach([2, 1, 1, 0], 0) is True


def test_more_edges():
    test = Solution()
    assert test.canReach([0, 1], 1) is True
    assert test.canReach([1, 0, 1], 2) is True  # Has to go left
    assert test.canReach([2, 3, 1, 1, 0], 0) is True
    assert test.canReach([3, 3, 3, 3, 0, 3], 0) is False


def test_big():
    test = Solution()
    # A long walk to the 0 at the end
    arr = [0 if i == 999 else 1 for i in range(1000)]
    assert test.canReach(arr, 0) is True


def test_big_no_way():
    test = Solution()
    # Steps of 2 never land on the last spot
    arr = [0 if i == 999 else 2 for i in range(1000)]
    assert test.canReach(arr, 0) is False
