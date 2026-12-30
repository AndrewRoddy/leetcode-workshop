from main import BrowserHistory


def test_examples():
    history = BrowserHistory("leetcode.com")
    history.visit("google.com")
    history.visit("facebook.com")
    history.visit("youtube.com")
    assert history.back(1) == "facebook.com"
    assert history.back(1) == "google.com"
    assert history.forward(1) == "facebook.com"
    history.visit("linkedin.com")
    assert history.forward(2) == "linkedin.com"
    assert history.back(2) == "google.com"
    assert history.back(7) == "leetcode.com"


def test_never_leaves_home():
    history = BrowserHistory("a.com")
    assert history.back(5) == "a.com"
    assert history.forward(5) == "a.com"


def test_visit_after_going_back():
    history = BrowserHistory("a.com")
    history.visit("b.com")
    history.visit("c.com")
    assert history.back(2) == "a.com"
    history.visit("d.com")
    assert history.forward(1) == "d.com"
    assert history.back(1) == "a.com"
    assert history.forward(9) == "d.com"  # b.com and c.com are gone
