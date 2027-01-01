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


def test_more_edges():
    test = Solution()
    assert test.isPalindrome(make_list([1, 2, 1, 2])) is False  # The halves match, but not backwards
    assert test.isPalindrome(make_list([1, 0, 0])) is False
    assert test.isPalindrome(make_list([1, 0, 2])) is False


def test_biggest():
    test = Solution()
    # 100,000 nodes, the most LeetCode allows
    values = [i % 10 if i < 50000 else (99999 - i) % 10 for i in range(100000)]
    assert test.isPalindrome(make_list(values)) is True


def test_one_different():
    test = Solution()
    # Only the last node is different
    values = [1 if i == 99999 else 0 for i in range(100000)]
    assert test.isPalindrome(make_list(values)) is False
