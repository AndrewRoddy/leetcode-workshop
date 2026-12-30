from main import Solution


def test_examples():
    test = Solution()
    assert test.isPalindrome(121) is True
    assert test.isPalindrome(-121) is False
    assert test.isPalindrome(10) is False


def test_edges():
    test = Solution()
    assert test.isPalindrome(0) is True
    assert test.isPalindrome(7) is True
    assert test.isPalindrome(1221) is True
    assert test.isPalindrome(1231) is False
    assert test.isPalindrome(2147483647) is False
