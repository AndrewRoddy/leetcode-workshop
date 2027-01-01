from main import OrderedStream


def test_examples():
    stream = OrderedStream(5)
    assert stream.insert(3, "ccccc") == []
    assert stream.insert(1, "aaaaa") == ["aaaaa"]
    assert stream.insert(2, "bbbbb") == ["bbbbb", "ccccc"]
    assert stream.insert(5, "eeeee") == []
    assert stream.insert(4, "ddddd") == ["ddddd", "eeeee"]


def test_one_value():
    stream = OrderedStream(1)
    assert stream.insert(1, "hello") == ["hello"]


def test_backwards():
    stream = OrderedStream(3)
    assert stream.insert(3, "ccccc") == []
    assert stream.insert(2, "bbbbb") == []
    assert stream.insert(1, "aaaaa") == ["aaaaa", "bbbbb", "ccccc"]


def word(id):
    """A different five letter word for every id"""
    return "".join("abcdefghij"[int(digit)] for digit in f"{id:05}")


def test_biggest_backwards():
    # 1000 values, the most LeetCode allows. Nothing comes out until the last one
    stream = OrderedStream(1000)
    for id in range(1000, 1, -1):
        assert stream.insert(id, word(id)) == []
    assert stream.insert(1, word(1)) == [word(id) for id in range(1, 1001)]


def test_biggest_in_order():
    # Each value comes straight out
    stream = OrderedStream(1000)
    for id in range(1, 1001):
        assert stream.insert(id, word(id)) == [word(id)]
