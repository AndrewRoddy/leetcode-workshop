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


def test_more_edges():
    test = Solution()
    assert test.isPalindrome(1001) is True  # Zeros in the middle
    assert test.isPalindrome(1000021) is False
    assert test.isPalindrome(1000030001) is False
    assert test.isPalindrome(2147447412) is True  # The biggest palindrome that fits in 32 bits
    assert test.isPalindrome(1234567899) is False  # Doesn't fit in 32 bits once reversed
