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
