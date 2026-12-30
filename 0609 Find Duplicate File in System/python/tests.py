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
