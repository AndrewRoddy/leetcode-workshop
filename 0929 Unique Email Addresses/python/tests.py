from main import Solution


def test_examples():
    test = Solution()
    assert test.numUniqueEmails(["test.email+alex@leetcode.com", "test.e.mail+bob.cathy@leetcode.com", "testemail+david@lee.tcode.com"]) == 2
    assert test.numUniqueEmails(["a@leetcode.com", "b@leetcode.com", "c@leetcode.com"]) == 3


def test_edges():
    test = Solution()
    assert test.numUniqueEmails(["a@x.com"]) == 1
    assert test.numUniqueEmails(["a.b@x.com", "ab@x.com", "a.b+c@x.com"]) == 1
    assert test.numUniqueEmails(["ab@x.y.com", "ab@xy.com"]) == 2  # Dots matter in the domain
    assert test.numUniqueEmails(["a+b+c@x.com", "a+d@x.com"]) == 1


def test_more_edges():
    test = Solution()
    assert test.numUniqueEmails(["a.b.c@x.com", "abc@x.com"]) == 1  # More than one dot
    assert test.numUniqueEmails(["ab@c.com", "a@bc.com"]) == 2  # The @ is in a different place
    assert test.numUniqueEmails(["a+b.c@x.com", "a+@x.com", "a@x.com"]) == 1
