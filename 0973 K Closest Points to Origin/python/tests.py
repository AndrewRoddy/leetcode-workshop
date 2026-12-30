from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.kClosest([[1, 3], [-2, 2]], 1)) == sorted([[-2, 2]])
    assert sorted(test.kClosest([[3, 3], [5, -1], [-2, 4]], 2)) == sorted([[3, 3], [-2, 4]])


def test_edges():
    test = Solution()
    assert sorted(test.kClosest([[0, 0]], 1)) == sorted([[0, 0]])
    assert sorted(test.kClosest([[1, 1], [2, 2]], 2)) == sorted([[1, 1], [2, 2]])  # All of them
    assert sorted(test.kClosest([[-10, 0], [0, 1], [5, 5]], 1)) == sorted([[0, 1]])
