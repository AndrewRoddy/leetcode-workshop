from main import Solution


def test_every_n():
    # Any answer works as long as both are positive, have no zeros, and sum to n
    # 2 to 10000 is every input LeetCode allows
    test = Solution()
    for n in range(2, 10001):
        out = test.getNoZeroIntegers(n)
        assert len(out) == 2, n
        assert out[0] > 0 and out[1] > 0, n
        assert "0" not in f"{out[0]}{out[1]}", n
        assert out[0] + out[1] == n, n
