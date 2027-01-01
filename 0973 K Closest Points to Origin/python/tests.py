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


def test_more_edges():
    test = Solution()
    assert sorted(test.kClosest([[0, 5], [3, 3]], 1)) == sorted([[3, 3]])  # 3 + 3 is more than 5, but it is still closer
    assert sorted(test.kClosest([[0, 4], [3, 3]], 1)) == sorted([[0, 4]])  # 3 is less than 4, but it is further away
    assert sorted(test.kClosest([[10000, 10000], [-9999, -9999], [1, -1]], 2)) == sorted([[-9999, -9999], [1, -1]])


def test_biggest():
    test = Solution()
    # 10,000 points, the most LeetCode allows, from furthest to closest
    points = [[9999 - i, 0] for i in range(10000)]
    assert sorted(test.kClosest(points, 3)) == sorted([[0, 0], [1, 0], [2, 0]])
