import pytest

from main import Solution


def test_examples():
    test = Solution()
    assert test.nthPersonGetsNthSeat(1) == pytest.approx(1.0)
    assert test.nthPersonGetsNthSeat(2) == pytest.approx(0.5)


def test_edges():
    test = Solution()
    assert test.nthPersonGetsNthSeat(3) == pytest.approx(0.5)
    assert test.nthPersonGetsNthSeat(100000) == pytest.approx(0.5)


def test_more_edges():
    test = Solution()
    assert test.nthPersonGetsNthSeat(10) == pytest.approx(0.5)
    assert test.nthPersonGetsNthSeat(99999) == pytest.approx(0.5)
