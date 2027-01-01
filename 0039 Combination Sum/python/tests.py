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


def test_more_edges():
    test = Solution()
    assert in_order(test.combinationSum([8, 7, 4, 3], 11)) == in_order([[3, 4, 4], [3, 8], [4, 7]])
    assert in_order(test.combinationSum([2, 4], 8)) == in_order([[2, 2, 2, 2], [2, 2, 4], [4, 4]])
    assert in_order(test.combinationSum([40], 40)) == in_order([[40]])
    assert in_order(test.combinationSum([3, 5, 8], 11)) == in_order([[3, 3, 5], [3, 8]])


def test_long_answer():
    test = Solution()
    # The only answer uses the 2 twenty times
    assert in_order(test.combinationSum([2, 39], 40)) == in_order([[2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2]])
