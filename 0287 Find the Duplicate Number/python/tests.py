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


def test_more_edges():
    test = Solution()
    assert test.findDuplicate([2, 2, 2, 2, 2]) == 2
    assert test.findDuplicate([1, 2, 3, 4, 4]) == 4
    assert test.findDuplicate([1, 4, 4, 2, 4]) == 4  # 3 is missing


def test_biggest():
    test = Solution()
    # 100,001 numbers, the most LeetCode allows. Only the last one is a repeat
    # Comparing every pair takes billions of steps
    nums = [i + 1 if i < 100000 else 77777 for i in range(100001)]
    assert test.findDuplicate(nums) == 77777
