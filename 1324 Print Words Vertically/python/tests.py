from main import Solution


def test_examples():
    test = Solution()
    assert test.printVertically("HOW ARE YOU") == ["HAY", "ORO", "WEU"]
    assert test.printVertically("TO BE OR NOT TO BE") == ["TBONTB", "OEROOE", "   T"]
    assert test.printVertically("CONTEST IS COMING") == ["CIC", "OSO", "N M", "T I", "E N", "S G", "T"]


def test_edges():
    test = Solution()
    assert test.printVertically("A") == ["A"]
    assert test.printVertically("HELLO") == ["H", "E", "L", "L", "O"]
    assert test.printVertically("A BC DEF") == ["ABD", " CE", "  F"]


def test_more_edges():
    test = Solution()
    assert test.printVertically("AB C DEF") == ["ACD", "B E", "  F"]
    assert test.printVertically("ABC D") == ["AD", "B", "C"]  # No spaces at the end
    assert test.printVertically("A B C") == ["ABC"]
