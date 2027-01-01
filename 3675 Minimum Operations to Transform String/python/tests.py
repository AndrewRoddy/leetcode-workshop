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


def test_more_edges():
    test = Solution()
    assert test.minOperations("az") == 1
    assert test.minOperations("mz") == 14
    assert test.minOperations("zzzzb") == 25  # Smallest letter at the end


def test_biggest():
    test = Solution()
    # 500,000 letters, the most LeetCode allows. Only the last one isn't an a
    s = "a" * 499999 + "b"
    assert test.minOperations(s) == 25
