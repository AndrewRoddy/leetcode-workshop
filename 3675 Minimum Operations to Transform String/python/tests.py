from main import Solution


def test_examples():
    test = Solution()
    assert test.minOperations("yz") == 2
    assert test.minOperations("a") == 0


def test_edges():
    test = Solution()
    assert test.minOperations("aaaaaaaaaa") == 0
    assert test.minOperations("z") == 1
    assert test.minOperations("b") == 25
    assert test.minOperations("zab") == 25  # Smallest letter isn't first
    assert test.minOperations("abcz") == 25
