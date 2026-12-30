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
