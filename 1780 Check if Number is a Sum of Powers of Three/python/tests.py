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
