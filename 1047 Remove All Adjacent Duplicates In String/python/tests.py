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


def test_biggest():
    # About 100,000 letters, the most LeetCode allows. Everything between z and y cancels out from the middle
    # Starting over after every removal takes billions of steps
    test = Solution()
    assert test.removeDuplicates("z" + "ab" * 24999 + "ba" * 24999 + "y") == "zy"
