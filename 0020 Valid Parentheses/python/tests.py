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
