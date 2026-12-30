from main import Solution


def test_examples():
    test = Solution()
    assert test.checkIfCanBreak("abc", "xya") is True
    assert test.checkIfCanBreak("abe", "acd") is False
    assert test.checkIfCanBreak("leetcodee", "interview") is True


def test_edges():
    test = Solution()
    assert test.checkIfCanBreak("a", "a") is True
    assert test.checkIfCanBreak("z", "a") is True  # s1 breaks s2
    assert test.checkIfCanBreak("az", "bb") is False
