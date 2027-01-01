from main import Solution


def test_examples():
    test = Solution()
    assert test.reconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]) == [[5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1]]
    assert test.reconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]) == [[4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0]]


def test_edges():
    test = Solution()
    assert test.reconstructQueue([[3, 0]]) == [[3, 0]]
    assert test.reconstructQueue([[5, 1], [5, 2], [5, 0]]) == [[5, 0], [5, 1], [5, 2]]  # All the same height
    assert test.reconstructQueue([[1, 0], [2, 0]]) == [[1, 0], [2, 0]]


def test_more_edges():
    test = Solution()
    assert test.reconstructQueue([[2, 0], [1, 1]]) == [[2, 0], [1, 1]]
    assert test.reconstructQueue([[9, 0], [7, 0], [1, 9], [3, 0], [2, 7], [5, 3], [6, 0], [3, 4], [6, 2], [5, 2]]) == [[3, 0], [6, 0], [7, 0], [5, 2], [3, 4], [5, 3], [6, 2], [2, 7], [9, 0], [1, 9]]


def test_biggest():
    test = Solution()
    # 2000 people, the most LeetCode allows. Nobody has anyone taller in front
    people = [[2000 - i, 0] for i in range(2000)]
    expected = [[i + 1, 0] for i in range(2000)]
    assert test.reconstructQueue(people) == expected


def test_biggest_same_height():
    test = Solution()
    people = [[5, 1999 - i] for i in range(2000)]
    expected = [[5, i] for i in range(2000)]
    assert test.reconstructQueue(people) == expected
