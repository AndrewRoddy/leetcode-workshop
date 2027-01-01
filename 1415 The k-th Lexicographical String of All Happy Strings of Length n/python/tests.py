from main import Solution


def test_examples():
    test = Solution()
    assert test.getHappyString(1, 3) == "c"
    assert test.getHappyString(1, 4) == ""
    assert test.getHappyString(3, 9) == "cab"


def test_edges():
    test = Solution()
    assert test.getHappyString(1, 1) == "a"
    assert test.getHappyString(2, 7) == ""  # Just past the last one
    assert test.getHappyString(2, 6) == "cb"  # The last one
    assert test.getHappyString(10, 100) == "abacbabacb"


def test_more_edges():
    test = Solution()
    assert test.getHappyString(3, 1) == "aba"
    assert test.getHappyString(3, 12) == "cbc"  # The last one
    assert test.getHappyString(3, 13) == ""  # Just past the last one
    assert test.getHappyString(3, 5) == "bab"  # The first one that starts with b
    assert test.getHappyString(10, 1) == "ababababab"
