from main import Solution


def test_examples():
    test = Solution()
    assert test.minOperations([1, 2]) == 1
    assert test.minOperations([5, 5, 5]) == 0


def test_edges():
    test = Solution()
    assert test.minOperations([7]) == 0
    assert test.minOperations([1, 2, 1]) == 1  # First and last match, middle doesn't
    assert test.minOperations([4, 4, 4, 5]) == 1
    assert test.minOperations([1, 2, 3]) == 1  # One operation is enough, however many are different
    assert test.minOperations([1, 2, 2]) == 1


def test_biggest():
    # 100 numbers, the most LeetCode allows
    test = Solution()
    assert test.minOperations(list(range(1, 101))) == 1
    assert test.minOperations([100000] * 100) == 0
