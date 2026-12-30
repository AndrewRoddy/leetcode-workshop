from main import Solution


def test_every_n():
    # Any answer works as long as it is n unique integers that sum to zero
    # 1 to 1000 is every input LeetCode allows
    test = Solution()
    for n in range(1, 1001):
        out = test.sumZero(n)
        assert len(out) == n, n
        assert len(set(out)) == n, n
        assert sum(out) == 0, n
