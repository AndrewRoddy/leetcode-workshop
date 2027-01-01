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


def test_more_edges():
    test = Solution()
    assert test.scoreOfParentheses("(())()") == 3
    assert test.scoreOfParentheses("((()()))") == 8
    assert test.scoreOfParentheses("()(())(()())") == 7


def test_deepest():
    test = Solution()
    # 50 brackets, the most LeetCode allows. Doubles 24 times
    s = "(" * 25 + ")" * 25
    assert test.scoreOfParentheses(s) == 16777216


def test_widest():
    test = Solution()
    s = "()" * 25
    assert test.scoreOfParentheses(s) == 25
