from main import Solution


def test_examples():
    test = Solution()
    assert test.findDuplicate([1, 3, 4, 2, 2]) == 2
    assert test.findDuplicate([3, 1, 3, 4, 2]) == 3
    assert test.findDuplicate([3, 3, 3, 3, 3]) == 3


def test_edges():
    test = Solution()
    assert test.findDuplicate([1, 1]) == 1
    assert test.findDuplicate([2, 5, 9, 6, 9, 3, 8, 9, 7, 1]) == 9
    assert test.findDuplicate([4, 1, 2, 4, 3]) == 4  # At both ends
