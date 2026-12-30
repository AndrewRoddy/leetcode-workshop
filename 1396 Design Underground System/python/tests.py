import pytest

from main import UndergroundSystem


def test_examples():
    system = UndergroundSystem()
    system.checkIn(45, "Leyton", 3)
    system.checkIn(32, "Paradise", 8)
    system.checkOut(45, "Waterloo", 15)
    system.checkOut(32, "Cambridge", 22)
    assert system.getAverageTime("Paradise", "Cambridge") == pytest.approx(14.0)
    system.checkIn(10, "Leyton", 24)
    system.checkOut(10, "Waterloo", 38)
    assert system.getAverageTime("Leyton", "Waterloo") == pytest.approx(13.0)


def test_decimals():
    system = UndergroundSystem()
    system.checkIn(1, "A", 1)
    system.checkOut(1, "B", 4)
    system.checkIn(1, "A", 5)
    system.checkOut(1, "B", 9)
    assert system.getAverageTime("A", "B") == pytest.approx(3.5)
    system.checkIn(2, "A", 10)
    system.checkOut(2, "B", 13)
    assert system.getAverageTime("A", "B") == pytest.approx(3.3333333333333335)


def test_both_directions():
    system = UndergroundSystem()
    system.checkIn(1, "A", 1)
    system.checkOut(1, "B", 11)
    system.checkIn(1, "B", 20)
    system.checkOut(1, "A", 40)
    assert system.getAverageTime("A", "B") == pytest.approx(10.0)
    assert system.getAverageTime("B", "A") == pytest.approx(20.0)
