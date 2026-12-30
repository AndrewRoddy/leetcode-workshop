from main import Solution


def in_order(groups):
    """The answer can be in any order, inside and out, so sort before comparing"""
    return sorted(sorted(group) for group in groups)


def test_examples():
    test = Solution()
    assert in_order(test.combine(4, 2)) == in_order([[1, 2], [1, 3], [1, 4], [2, 3], [2, 4], [3, 4]])
    assert in_order(test.combine(1, 1)) == in_order([[1]])


def test_edges():
    test = Solution()
    assert in_order(test.combine(3, 3)) == in_order([[1, 2, 3]])
    assert in_order(test.combine(3, 1)) == in_order([[1], [2], [3]])
    assert in_order(test.combine(5, 4)) == in_order([[1, 2, 3, 4], [1, 2, 3, 5], [1, 2, 4, 5], [1, 3, 4, 5], [2, 3, 4, 5]])
