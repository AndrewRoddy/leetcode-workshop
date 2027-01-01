from main import Solution


def test_examples():
    test = Solution()
    assert test.checkPowersOfThree(12) is True
    assert test.checkPowersOfThree(91) is True
    assert test.checkPowersOfThree(21) is False


def test_edges():
    test = Solution()
    assert test.checkPowersOfThree(1) is True
    assert test.checkPowersOfThree(2) is False  # Would need 1 twice
    assert test.checkPowersOfThree(6) is False
    assert test.checkPowersOfThree(4782969) is True  # 3^14
    assert test.checkPowersOfThree(10000000) is False


def test_more_edges():
    test = Solution()
    assert test.checkPowersOfThree(3) is True
    assert test.checkPowersOfThree(4) is True  # 1 + 3
    assert test.checkPowersOfThree(5) is False
    assert test.checkPowersOfThree(4782970) is True  # 3^14 + 1
    assert test.checkPowersOfThree(4782971) is False  # 3^14 + 1 + 1
    assert test.checkPowersOfThree(7174453) is True  # Every power from 1 to 3^14
    assert test.checkPowersOfThree(9565938) is False  # 3^14 twice
