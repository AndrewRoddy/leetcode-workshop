from main import Solution


def test_examples():
    test = Solution()
    assert test.nextGreaterElements([1, 2, 1]) == [2, -1, 2]
    assert test.nextGreaterElements([1, 2, 3, 4, 3]) == [2, 3, 4, -1, 4]


def test_edges():
    test = Solution()
    assert test.nextGreaterElements([5]) == [-1]
    assert test.nextGreaterElements([3, 3, 3]) == [-1, -1, -1]
    assert test.nextGreaterElements([5, 4, 3, 2, 1]) == [-1, 5, 5, 5, 5]
    assert test.nextGreaterElements([-2, -1]) == [-1, -1]  # The first answer really is the number -1
