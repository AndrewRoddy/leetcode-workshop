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


def test_similar_names():
    # Both pairs look the same when joined together
    system = UndergroundSystem()
    system.checkIn(1, "ab", 1)
    system.checkIn(2, "a", 1)
    system.checkOut(1, "c", 11)
    system.checkOut(2, "bc", 21)
    assert system.getAverageTime("ab", "c") == pytest.approx(10.0)
    assert system.getAverageTime("a", "bc") == pytest.approx(20.0)


def test_many_people():
    # 5000 people who are all inside at the same time. Trips take 10001 to 15000
    system = UndergroundSystem()
    for i in range(1, 5001):
        system.checkIn(i, "A", i)
    for i in range(1, 5001):
        system.checkOut(i, "B", 10000 + 2 * i)
    assert system.getAverageTime("A", "B") == pytest.approx(12500.5)
