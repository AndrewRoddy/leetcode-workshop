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


def test_more_edges():
    test = Solution()
    assert test.checkIfCanBreak("yopumzgd", "pamntyya") is True
    assert test.checkIfCanBreak("qvzodmpcmcwi", "jyzhkdsmmlai") is False
    assert test.checkIfCanBreak("aab", "bba") is True  # s2 breaks s1
    assert test.checkIfCanBreak("abz", "bcc") is False


def test_biggest():
    test = Solution()
    # 100,000 letters, the most LeetCode allows
    s1 = "ba" * 50000
    s2 = "cb" * 50000
    assert test.checkIfCanBreak(s1, s2) is True


def test_biggest_neither():
    test = Solution()
    s1 = "az" * 50000
    s2 = "b" * 100000
    assert test.checkIfCanBreak(s1, s2) is False
