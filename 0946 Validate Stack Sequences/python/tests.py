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


def test_more_edges():
    test = Solution()
    assert test.validateStackSequences([1, 2], [2, 1]) is True
    assert test.validateStackSequences([1, 2, 3, 4], [2, 4, 3, 1]) is True
    assert test.validateStackSequences([1, 2, 3, 4], [4, 1, 2, 3]) is False
    assert test.validateStackSequences([2, 1, 0], [1, 2, 0]) is True


def test_biggest():
    test = Solution()
    # 1000 numbers, the most LeetCode allows, popped in the opposite order
    pushed = list(range(1000))
    popped = [999 - i for i in range(1000)]
    assert test.validateStackSequences(pushed, popped) is True


def test_biggest_wrong_order():
    test = Solution()
    # After popping the 999, the 998 has to come before the 0
    pushed = list(range(1000))
    popped = [999 if i == 0 else i - 1 for i in range(1000)]
    assert test.validateStackSequences(pushed, popped) is False
