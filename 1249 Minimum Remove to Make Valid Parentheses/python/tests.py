from main import Solution


def test_examples():
    test = Solution()
    assert test.minRemoveToMakeValid("lee(t(c)o)de)") in ["lee(t(c)o)de", "lee(t(c)ode)", "lee(t(co)de)"]
    assert test.minRemoveToMakeValid("a)b(c)d") in ["ab(c)d"]
    assert test.minRemoveToMakeValid("))((") in [""]


def test_edges():
    test = Solution()
    assert test.minRemoveToMakeValid("abc") in ["abc"]
    assert test.minRemoveToMakeValid("(a(b(c)d)") in ["(a(bc)d)", "(ab(c)d)", "a(b(c)d)"]
    assert test.minRemoveToMakeValid(")a(") in ["a"]


def test_more_edges():
    test = Solution()
    assert test.minRemoveToMakeValid("())()(((") in ["()()"]
    assert test.minRemoveToMakeValid("(") in [""]
    assert test.minRemoveToMakeValid("a(b)c") in ["a(b)c"]  # Nothing to remove
    assert test.minRemoveToMakeValid("((a)") in ["(a)"]


def test_biggest():
    test = Solution()
    # 100,000 brackets, the most LeetCode allows. None of them match
    s = ")" * 50000 + "(" * 50000
    assert test.minRemoveToMakeValid(s) in [""]


def test_biggest_mixed():
    test = Solution()
    # Only the letter in the middle is left
    s = ")" * 50000 + "x" + "(" * 49999
    assert test.minRemoveToMakeValid(s) in ["x"]
