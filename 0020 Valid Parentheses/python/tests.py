from main import Solution


def test_examples():
    test = Solution()
    assert test.isValid("()") is True
    assert test.isValid("()[]{}") is True
    assert test.isValid("(]") is False
    assert test.isValid("([])") is True


def test_edges():
    test = Solution()
    assert test.isValid("(") is False  # Never closed
    assert test.isValid(")") is False
    assert test.isValid("([)]") is False  # Closed in the wrong order
    assert test.isValid("((") is False
    assert test.isValid("{[()()]}") is True


def test_more_edges():
    test = Solution()
    assert test.isValid("){") is False
    assert test.isValid("}{") is False  # One of each, in the wrong order
    assert test.isValid("()]") is False  # An extra one at the end
    assert test.isValid("[({})]") is True
    assert test.isValid("(()") is False


def test_biggest():
    test = Solution()
    # 10,000 brackets, the most LeetCode allows
    s = "(" * 5000 + ")" * 5000
    assert test.isValid(s) is True


def test_biggest_wrong_end():
    test = Solution()
    # Only the last bracket is wrong
    s = "(" * 5000 + ")" * 4999 + "]"
    assert test.isValid(s) is False
