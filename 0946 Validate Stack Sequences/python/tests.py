from main import Solution


def test_examples():
    test = Solution()
    assert test.validateStackSequences([1, 2, 3, 4, 5], [4, 5, 3, 2, 1]) is True
    assert test.validateStackSequences([1, 2, 3, 4, 5], [4, 3, 5, 1, 2]) is False


def test_edges():
    test = Solution()
    assert test.validateStackSequences([0], [0]) is True
    assert test.validateStackSequences([1, 2, 3], [1, 2, 3]) is True  # Pop right after each push
    assert test.validateStackSequences([1, 2, 3], [3, 1, 2]) is False
