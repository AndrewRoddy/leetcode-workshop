from main import Solution


def test_examples():
    test = Solution()
    assert test.peopleAwareOfSecret(6, 2, 4) == 5
    assert test.peopleAwareOfSecret(4, 1, 3) == 6


def test_share_once():
    # Everyone shares once then forgets, so only the newest two people know
    assert Solution().peopleAwareOfSecret(5, 1, 2) == 2


def test_nobody_forgets():
    # Nobody forgets in time, so it doubles every day
    assert Solution().peopleAwareOfSecret(1000, 1, 1000) == pow(2, 999, 10**9 + 7)


def test_more_edges():
    test = Solution()
    assert test.peopleAwareOfSecret(2, 1, 2) == 2
    assert test.peopleAwareOfSecret(10, 3, 5) == 5
    assert test.peopleAwareOfSecret(1000, 500, 1000) == 501
    assert test.peopleAwareOfSecret(1000, 1, 2) == 2
