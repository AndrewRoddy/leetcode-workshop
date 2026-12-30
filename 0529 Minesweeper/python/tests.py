from main import Solution


def test_examples():
    test = Solution()
    assert test.updateBoard([["E", "E", "E", "E", "E"], ["E", "E", "M", "E", "E"], ["E", "E", "E", "E", "E"], ["E", "E", "E", "E", "E"]], [3, 0]) == [["B", "1", "E", "1", "B"], ["B", "1", "M", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]]
    assert test.updateBoard([["B", "1", "E", "1", "B"], ["B", "1", "M", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]], [1, 2]) == [["B", "1", "E", "1", "B"], ["B", "1", "X", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]]


def test_edges():
    test = Solution()
    assert test.updateBoard([["E"]], [0, 0]) == [["B"]]
    assert test.updateBoard([["M"]], [0, 0]) == [["X"]]
    assert test.updateBoard([["M", "E"], ["E", "M"]], [0, 1]) == [["M", "2"], ["E", "M"]]  # Next to a mine, so nothing else is revealed
    assert test.updateBoard([["M", "M", "M"], ["M", "E", "M"], ["M", "M", "M"]], [1, 1]) == [["M", "M", "M"], ["M", "8", "M"], ["M", "M", "M"]]
