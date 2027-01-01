from main import Solution


def in_order(groups):
    """The answer can be in any order, inside and out, so sort before comparing"""
    return sorted(sorted(group) for group in groups)


def test_examples():
    test = Solution()
    assert in_order(test.combinationSum3(3, 7)) == in_order([[1, 2, 4]])
    assert in_order(test.combinationSum3(3, 9)) == in_order([[1, 2, 6], [1, 3, 5], [2, 3, 4]])
    assert in_order(test.combinationSum3(4, 1)) == in_order([])


def test_edges():
    test = Solution()
    assert in_order(test.combinationSum3(9, 45)) == in_order([[1, 2, 3, 4, 5, 6, 7, 8, 9]])  # Uses every number
    assert in_order(test.combinationSum3(2, 18)) == in_order([])  # Can't use 9 twice
    assert in_order(test.combinationSum3(2, 17)) == in_order([[8, 9]])


def test_more_edges():
    test = Solution()
    assert in_order(test.combinationSum3(4, 10)) == in_order([[1, 2, 3, 4]])  # The smallest four
    assert in_order(test.combinationSum3(3, 15)) == in_order([[1, 5, 9], [1, 6, 8], [2, 4, 9], [2, 5, 8], [2, 6, 7], [3, 4, 8], [3, 5, 7], [4, 5, 6]])
    assert in_order(test.combinationSum3(8, 36)) == in_order([[1, 2, 3, 4, 5, 6, 7, 8]])
    assert in_order(test.combinationSum3(2, 3)) == in_order([[1, 2]])
    assert in_order(test.combinationSum3(9, 44)) == in_order([])
