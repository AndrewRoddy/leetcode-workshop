from linked_list import make_list
from main import Solution


def test_examples():
    test = Solution()
    assert test.isPalindrome(make_list([1, 2, 2, 1])) is True
    assert test.isPalindrome(make_list([1, 2])) is False


def test_edges():
    test = Solution()
    assert test.isPalindrome(make_list([1])) is True
    assert test.isPalindrome(make_list([1, 2, 1])) is True
    assert test.isPalindrome(make_list([1, 2, 3, 1])) is False
    assert test.isPalindrome(make_list([1, 1, 2, 1])) is False
