from main import Solution


def test_examples():
    test = Solution()
    assert test.minAddToMakeValid("())") == 1
    assert test.minAddToMakeValid("(((") == 3


def test_edges():
    test = Solution()
    assert test.minAddToMakeValid("()") == 0
    assert test.minAddToMakeValid(")(") == 2  # Even, but in the wrong order
    assert test.minAddToMakeValid("()))((") == 4


def test_more_edges():
    test = Solution()
    assert test.minAddToMakeValid("(()") == 1
    assert test.minAddToMakeValid("())(") == 2
    assert test.minAddToMakeValid("))((") == 4
    assert test.minAddToMakeValid("(())()") == 0


def test_biggest():
    test = Solution()
    # 1000 brackets, the most LeetCode allows
    s = ")" * 500 + "(" * 500
    assert test.minAddToMakeValid(s) == 1000


def test_biggest_valid():
    test = Solution()
    s = "(" * 500 + ")" * 500
    assert test.minAddToMakeValid(s) == 0
