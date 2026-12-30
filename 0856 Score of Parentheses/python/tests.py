from main import Solution


def test_examples():
    test = Solution()
    assert test.scoreOfParentheses("()") == 1
    assert test.scoreOfParentheses("(())") == 2
    assert test.scoreOfParentheses("()()") == 2


def test_edges():
    test = Solution()
    assert test.scoreOfParentheses("(()(()))") == 6  # 2 * (1 + 2 * 1)
    assert test.scoreOfParentheses("((()))()") == 5
    assert test.scoreOfParentheses("(()())") == 4
