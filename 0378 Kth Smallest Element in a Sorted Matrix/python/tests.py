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
