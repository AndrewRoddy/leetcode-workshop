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


def test_more_edges():
    test = Solution()
    assert test.fractionAddition("1/2-1/6") == "1/3"  # Simplified
    assert test.fractionAddition("-5/2+10/3+7/9") == "29/18"
    assert test.fractionAddition("-1/3-1/3-1/3") == "-1/1"
    assert test.fractionAddition("10/1-1/10") == "99/10"
    assert test.fractionAddition("1/2+1/3+1/4+1/5+1/6+1/7+1/8+1/9+1/10+1/1") == "7381/2520"  # Ten fractions, the most LeetCode allows
