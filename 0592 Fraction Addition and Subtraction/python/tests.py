from main import Solution


def test_examples():
    test = Solution()
    assert test.fractionAddition("-1/2+1/2") == "0/1"
    assert test.fractionAddition("-1/2+1/2+1/3") == "1/3"
    assert test.fractionAddition("1/3-1/2") == "-1/6"


def test_edges():
    test = Solution()
    assert test.fractionAddition("5/3+1/3") == "2/1"  # A whole number
    assert test.fractionAddition("7/10") == "7/10"
    assert test.fractionAddition("-1/10-9/10") == "-1/1"  # Two digits
    assert test.fractionAddition("1/2+1/3+1/4") == "13/12"
