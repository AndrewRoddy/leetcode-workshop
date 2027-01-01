from main import Solution


def test_examples():
    test = Solution()
    assert test.findJudge(2, [[1, 2]]) == 2
    assert test.findJudge(3, [[1, 3], [2, 3]]) == 3
    assert test.findJudge(3, [[1, 3], [2, 3], [3, 1]]) == -1


def test_edges():
    test = Solution()
    assert test.findJudge(1, []) == 1  # Nobody else has to trust them
    assert test.findJudge(2, []) == -1
    assert test.findJudge(3, [[1, 2], [2, 3]]) == -1
    assert test.findJudge(4, [[1, 3], [1, 4], [2, 3], [2, 4], [4, 3]]) == 3


def test_more_edges():
    test = Solution()
    assert test.findJudge(4, [[1, 2], [3, 2]]) == -1  # 4 doesn't trust anyone, but 4 isn't trusted either
    assert test.findJudge(3, [[1, 2], [3, 2], [2, 1]]) == -1  # Everyone trusts 2, but 2 trusts 1


def test_biggest():
    test = Solution()
    # 1000 people, the most LeetCode allows. Everyone trusts the last one
    trust = [[i + 1, 1000] for i in range(999)]
    assert test.findJudge(1000, trust) == 1000
