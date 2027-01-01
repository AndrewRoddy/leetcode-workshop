from main import Solution


def test_examples():
    test = Solution()
    assert test.kthSmallest([[1, 5, 9], [10, 11, 13], [12, 13, 15]], 8) == 13
    assert test.kthSmallest([[-5]], 1) == -5


def test_edges():
    test = Solution()
    assert test.kthSmallest([[1, 2], [1, 3]], 2) == 1  # A repeat
    assert test.kthSmallest([[1, 2], [1, 3]], 4) == 3  # The largest
    assert test.kthSmallest([[-9, -4, 0], [-7, 2, 5], [1, 3, 8]], 5) == 1


def test_more_edges():
    test = Solution()
    assert test.kthSmallest([[1, 3, 5], [6, 7, 12], [11, 14, 14]], 6) == 11
    assert test.kthSmallest([[1, 2, 3], [4, 5, 6], [7, 8, 9]], 5) == 5
    assert test.kthSmallest([[-1000000000, 0], [0, 1000000000]], 4) == 1000000000


def test_biggest():
    test = Solution()
    # 300 by 300, the most LeetCode allows. The 299 is on the diagonal, right in the middle
    matrix = [[row + column for column in range(300)] for row in range(300)]
    assert test.kthSmallest(matrix, 45000) == 299


def test_biggest_last():
    test = Solution()
    matrix = [[row + column for column in range(300)] for row in range(300)]
    assert test.kthSmallest(matrix, 90000) == 598
