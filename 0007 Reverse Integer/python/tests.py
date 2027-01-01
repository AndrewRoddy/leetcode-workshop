from main import Solution


def test_examples():
    test = Solution()
    assert test.reverse(123) == 321
    assert test.reverse(-123) == -321
    assert test.reverse(120) == 21


def test_edges():
    test = Solution()
    assert test.reverse(0) == 0
    assert test.reverse(-2147483412) == -2143847412


def test_too_big():
    # Doesn't fit in 32 bits once reversed. Python ints never overflow, so this needs its own check
    test = Solution()
    assert test.reverse(1534236469) == 0
    assert test.reverse(2**31 - 1) == 0
    assert test.reverse(-(2**31)) == 0


def test_more_edges():
    test = Solution()
    assert test.reverse(-10) == -1
    assert test.reverse(1000000003) == 0  # 3000000001 is too big
    assert test.reverse(1463847412) == 2147483641  # Just fits
    assert test.reverse(-1463847412) == -2147483641
    assert test.reverse(-1563847412) == 0
    assert test.reverse(900000) == 9
