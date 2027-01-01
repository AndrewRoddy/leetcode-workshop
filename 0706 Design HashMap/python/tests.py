from main import MyHashMap


def test_examples():
    map = MyHashMap()
    map.put(1, 1)
    map.put(2, 2)
    assert map.get(1) == 1
    assert map.get(3) == -1
    map.put(2, 1)
    assert map.get(2) == 1
    map.remove(2)
    assert map.get(2) == -1


def test_edges():
    map = MyHashMap()
    map.remove(5)  # Removing a missing key does nothing
    map.put(0, 0)
    assert map.get(0) == 0
    map.put(1000000, 7)
    assert map.get(1000000) == 7
    assert map.get(0) == 0


def test_possible_collisions():
    map = MyHashMap()
    map.put(1, 10)
    map.put(1001, 20)
    map.put(10001, 30)
    map.remove(1001)
    assert map.get(1) == 10
    assert map.get(1001) == -1
    assert map.get(10001) == 30


def test_biggest():
    # 3000 keys, spread over the whole range. Then half of them are removed
    map = MyHashMap()
    for i in range(3000):
        map.put(i * 331, i)
    for i in range(0, 3000, 2):
        map.remove(i * 331)
    for i in range(3000):
        assert map.get(i * 331) == (-1 if i % 2 == 0 else i)


def test_put_back():
    map = MyHashMap()
    map.put(3, 4)
    map.remove(3)
    map.put(3, 5)
    assert map.get(3) == 5
    map.put(3, 0)
    assert map.get(3) == 0  # A 0 isn't the same as missing
