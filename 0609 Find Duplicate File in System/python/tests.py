from main import Solution


def in_order(groups):
    """The answer can be in any order, inside and out, so sort before comparing"""
    return sorted(sorted(group) for group in groups)


def test_examples():
    test = Solution()
    assert in_order(test.findDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"])) == in_order([["root/a/2.txt", "root/c/d/4.txt", "root/4.txt"], ["root/a/1.txt", "root/c/3.txt"]])
    assert in_order(test.findDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)"])) == in_order([["root/a/2.txt", "root/c/d/4.txt"], ["root/a/1.txt", "root/c/3.txt"]])


def test_edges():
    test = Solution()
    assert in_order(test.findDuplicate(["root 1.txt(a) 2.txt(b)"])) == in_order([])  # No matches
    assert in_order(test.findDuplicate(["root 1.txt(same) 2.txt(same)"])) == in_order([["root/1.txt", "root/2.txt"]])  # Both in one folder


def test_more_edges():
    test = Solution()
    assert in_order(test.findDuplicate(["a x.txt(1)", "b x.txt(2)"])) == in_order([])  # The same name, but different contents
    assert in_order(test.findDuplicate(["a x.txt(1)", "b y.txt(1)", "c z.txt(1)"])) == in_order([["a/x.txt", "b/y.txt", "c/z.txt"]])  # Three matches
    assert in_order(test.findDuplicate(["a x.txt(1) y.txt(2)", "b z.txt(2) w.txt(3)"])) == in_order([["a/y.txt", "b/z.txt"]])  # Only one of them has a match


def test_biggest():
    test = Solution()
    # 20,000 folders, the most LeetCode allows. Every file has one match
    paths = [f"d{i} f.txt(c{i % 10000})" for i in range(20000)]
    expected = [[f"d{i}/f.txt", f"d{i + 10000}/f.txt"] for i in range(10000)]
    assert in_order(test.findDuplicate(paths)) == in_order(expected)
