from main import Solution


def test_examples():
    test = Solution()
    assert test.minSetSize([3, 3, 3, 3, 5, 5, 5, 2, 2, 7]) == 2
    assert test.minSetSize([7, 7, 7, 7, 7, 7]) == 1


def test_edges():
    test = Solution()
    assert test.minSetSize([1, 9]) == 1
    assert test.minSetSize([1, 2, 3, 4, 5, 6]) == 3  # All different
    assert test.minSetSize([1, 1, 2, 3]) == 1  # Exactly half


def test_more_edges():
    test = Solution()
    assert test.minSetSize([1, 1, 2, 2, 3, 3, 4, 4, 5, 6]) == 3
    assert test.minSetSize([9, 77, 63, 22, 92, 9, 14, 54, 8, 38, 18, 19, 38, 68, 58, 19]) == 5
    assert test.minSetSize([1, 2, 2, 2]) == 1  # The most common isn't first


def test_biggest():
    test = Solution()
    # 100,000 numbers, the most LeetCode allows. All different
    arr = [i + 1 for i in range(100000)]
    assert test.minSetSize(arr) == 50000


def test_biggest_pairs():
    test = Solution()
    arr = [i // 2 + 1 for i in range(100000)]
    assert test.minSetSize(arr) == 25000
