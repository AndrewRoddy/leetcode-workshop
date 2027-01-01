from main import Solution


def test_examples():
    test = Solution()
    assert test.mergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]) is True
    assert test.mergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]) is False
    assert test.mergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]) is True


def test_edges():
    test = Solution()
    assert test.mergeTriplets([[1, 2, 3]], [1, 2, 3]) is True  # Already there
    assert test.mergeTriplets([[1, 2, 3]], [3, 2, 1]) is False
    assert test.mergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5]) is False  # The only 5 in front comes with a 9


def test_more_edges():
    test = Solution()
    assert test.mergeTriplets([[1, 1, 1], [5, 1, 1], [1, 5, 1]], [5, 5, 1]) is True
    assert test.mergeTriplets([[3, 5, 1], [10, 5, 7]], [3, 5, 7]) is False  # The only 7 comes with a 10
    assert test.mergeTriplets([[2, 2, 2]], [1, 1, 1]) is False


def test_biggest():
    test = Solution()
    # 100,000 triplets, the most LeetCode allows
    triplets = [[1, 1, i % 999 + 1] for i in range(100000)]
    assert test.mergeTriplets(triplets, [1, 1, 999]) is True


def test_biggest_no_match():
    test = Solution()
    triplets = [[1, 1, i % 999 + 1] for i in range(100000)]
    assert test.mergeTriplets(triplets, [2, 1, 999]) is False
