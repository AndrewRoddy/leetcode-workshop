from main import Solution


def test_examples():
    test = Solution()
    assert test.removeDuplicates("abbaca") == "ca"
    assert test.removeDuplicates("azxxzy") == "ay"


def test_edges():
    test = Solution()
    assert test.removeDuplicates("a") == "a"
    assert test.removeDuplicates("aa") == ""
    assert test.removeDuplicates("aaa") == "a"  # Only two are removed at a time
    assert test.removeDuplicates("abccba") == ""
    assert test.removeDuplicates("abc") == "abc"
