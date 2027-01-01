from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.intersect([1, 2, 2, 1], [2, 2])) == sorted([2, 2])
    assert sorted(test.intersect([4, 9, 5], [9, 4, 9, 8, 4])) == sorted([4, 9])


def test_edges():
    test = Solution()
    assert sorted(test.intersect([1], [2])) == sorted([])
    assert sorted(test.intersect([3], [3])) == sorted([3])
    assert sorted(test.intersect([1, 1, 1], [1, 1])) == sorted([1, 1])
    assert sorted(test.intersect([10, 2, 10], [10, 10, 2])) == sorted([2, 10, 10])


def test_more_edges():
    test = Solution()
    assert sorted(test.intersect([1, 2, 2, 3], [2, 3, 3])) == sorted([2, 3])


def test_biggest():
    test = Solution()
    # 1000 numbers each, the most LeetCode allows, in opposite orders
    nums1 = list(range(1000))
    nums2 = [999 - i for i in range(1000)]
    expected = list(range(1000))
    assert sorted(test.intersect(nums1, nums2)) == sorted(expected)


def test_many_repeats():
    test = Solution()
    # 100 of each digit, and 50 of each digit up to 4
    nums1 = [i % 10 for i in range(1000)]
    nums2 = [i % 5 for i in range(250)]
    expected = [i // 50 for i in range(250)]
    assert sorted(test.intersect(nums1, nums2)) == sorted(expected)
