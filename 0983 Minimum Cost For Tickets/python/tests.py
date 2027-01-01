import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.mincostTickets([1, 4, 6, 7, 8, 20], [2, 7, 15]) == 11
    assert test.mincostTickets([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31], [2, 7, 15]) == 17


def test_edges():
    test = Solution()
    assert test.mincostTickets([5], [2, 7, 15]) == 2
    assert test.mincostTickets([5], [9, 3, 7]) == 3  # The 7-day pass is cheaper than the 1-day
    assert test.mincostTickets([1, 365], [2, 7, 15]) == 4


def test_more_edges():
    test = Solution()
    assert test.mincostTickets([1, 7], [5, 5, 99]) == 5  # 7 days covers the 1st to the 7th
    assert test.mincostTickets([1, 8], [5, 5, 99]) == 10  # But not the 8th
    assert test.mincostTickets([1, 30], [9, 9, 9]) == 9
    assert test.mincostTickets([1, 31], [9, 9, 9]) == 18
    assert test.mincostTickets([1, 2, 3], [5, 20, 4]) == 4  # The 30-day pass is the cheapest


def test_biggest():
    test = Solution()
    # Every day of the year. Twelve 30-day passes and one 7-day pass
    # Too slow without saving earlier answers
    days = [i + 1 for i in range(365)]
    assert test.mincostTickets(days, [2, 7, 15]) == 187
