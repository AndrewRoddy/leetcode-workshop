from main import Solution


def test_examples():
    test = Solution()
    assert test.mincostTickets([1, 4, 6, 7, 8, 20], [2, 7, 15]) == 11
    assert test.mincostTickets([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31], [2, 7, 15]) == 17


def test_edges():
    test = Solution()
    assert test.mincostTickets([5], [2, 7, 15]) == 2
    assert test.mincostTickets([5], [9, 3, 7]) == 3  # The 7-day pass is cheaper than the 1-day
    assert test.mincostTickets([1, 365], [2, 7, 15]) == 4
