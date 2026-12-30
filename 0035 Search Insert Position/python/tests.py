from main import Solution


def test_examples():
    test = Solution()
    assert test.searchInsert([1, 3, 5, 6], 5) == 2
    assert test.searchInsert([1, 3, 5, 6], 2) == 1
    assert test.searchInsert([1, 3, 5, 6], 7) == 4


def test_edges():
    test = Solution()
    assert test.searchInsert([1, 3, 5, 6], 0) == 0  # At the start
    assert test.searchInsert([1], 1) == 0
    assert test.searchInsert([1], 2) == 1
    assert test.searchInsert([-5, -2, 0, 4, 9], 4) == 3
