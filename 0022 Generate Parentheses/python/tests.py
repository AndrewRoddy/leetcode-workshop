from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.generateParenthesis(3)) == sorted(["((()))", "(()())", "(())()", "()(())", "()()()"])
    assert sorted(test.generateParenthesis(1)) == sorted(["()"])


def test_two_pairs():
    test = Solution()
    assert sorted(test.generateParenthesis(2)) == sorted(["(())", "()()"])


def test_four_pairs():
    test = Solution()
    assert sorted(test.generateParenthesis(4)) == sorted(["(((())))", "((()()))", "((())())", "((()))()", "(()(()))", "(()()())", "(()())()", "(())(())", "(())()()", "()((()))", "()(()())", "()(())()", "()()(())", "()()()()"])
