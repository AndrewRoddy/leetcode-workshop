from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.intersect([1, 2, 2, 1], [2, 2])) == sorted([2, 2])
    assert sorted(test.intersect([4, 9, 5], [9, 4, 9, 8, 4])) == sorted([4, 9])


def test_edges():
    test = Solution()
    assert sorted(test.intersect([1], [2])) == sorted([])
    assert sorted(test.intersect([3], [3])) == sorted([3])
    assert sorted(test.intersect([1, 1, 1], [1, 1])) == sorted([1, 1])
    assert sorted(test.intersect([10, 2, 10], [10, 10, 2])) == sorted([2, 10, 10])
