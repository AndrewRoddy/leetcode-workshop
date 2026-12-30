from main import Solution


def in_order(groups):
    """The answer can be in any order, inside and out, so sort before comparing"""
    return sorted(sorted(group) for group in groups)


def test_examples():
    test = Solution()
    assert in_order(test.combinationSum([2, 3, 6, 7], 7)) == in_order([[2, 2, 3], [7]])
    assert in_order(test.combinationSum([2, 3, 5], 8)) == in_order([[2, 2, 2, 2], [2, 3, 3], [3, 5]])
    assert in_order(test.combinationSum([2], 1)) == in_order([])


def test_edges():
    test = Solution()
    assert in_order(test.combinationSum([5], 5)) == in_order([[5]])
    assert in_order(test.combinationSum([7, 3, 2], 7)) == in_order([[2, 2, 3], [7]])  # The candidates aren't always sorted
    assert in_order(test.combinationSum([4, 6], 9)) == in_order([])
