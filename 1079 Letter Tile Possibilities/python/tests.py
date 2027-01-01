from main import Solution


def test_examples():
    test = Solution()
    assert test.numTilePossibilities("AAB") == 8
    assert test.numTilePossibilities("AAABBC") == 188
    assert test.numTilePossibilities("V") == 1


def test_edges():
    test = Solution()
    assert test.numTilePossibilities("AA") == 2
    assert test.numTilePossibilities("AB") == 4
    assert test.numTilePossibilities("AAAAAAA") == 7
    assert test.numTilePossibilities("ABCDEFG") == 13699  # All different


def test_more_edges():
    test = Solution()
    assert test.numTilePossibilities("AABB") == 18
    assert test.numTilePossibilities("ABC") == 15
    assert test.numTilePossibilities("AAABBBC") == 447
