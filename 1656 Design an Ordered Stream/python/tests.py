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
