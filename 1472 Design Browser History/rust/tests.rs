use crate::BrowserHistory;

#[test]
fn examples() {
    let mut history = BrowserHistory::new("leetcode.com".to_string());
    history.visit("google.com".to_string());
    history.visit("facebook.com".to_string());
    history.visit("youtube.com".to_string());
    assert_eq!(history.back(1), "facebook.com");
    assert_eq!(history.back(1), "google.com");
    assert_eq!(history.forward(1), "facebook.com");
    history.visit("linkedin.com".to_string());
    assert_eq!(history.forward(2), "linkedin.com");
    assert_eq!(history.back(2), "google.com");
    assert_eq!(history.back(7), "leetcode.com");
}

#[test]
fn never_leaves_home() {
    let mut history = BrowserHistory::new("a.com".to_string());
    assert_eq!(history.back(5), "a.com");
    assert_eq!(history.forward(5), "a.com");
}

#[test]
fn visit_after_going_back() {
    let mut history = BrowserHistory::new("a.com".to_string());
    history.visit("b.com".to_string());
    history.visit("c.com".to_string());
    assert_eq!(history.back(2), "a.com");
    history.visit("d.com".to_string());
    assert_eq!(history.forward(1), "d.com");
    assert_eq!(history.back(1), "a.com");
    assert_eq!(history.forward(9), "d.com"); // b.com and c.com are gone
}

/// A different address for every number
fn site(i: u8) -> String {
    format!("{}{}.com", (b'a' + i / 26) as char, (b'a' + i % 26) as char)
}

#[test]
fn many_pages() {
    // 100 pages after the first, like aa.com and ab.com
    let mut history = BrowserHistory::new("home.com".to_string());
    for i in 0..100 {
        history.visit(site(i));
    }
    assert_eq!(history.back(1), site(98));
    assert_eq!(history.back(99), "home.com");
    assert_eq!(history.forward(50), site(49));
    history.visit("new.com".to_string());
    assert_eq!(history.forward(100), "new.com");
    assert_eq!(history.back(1), site(49));
    assert_eq!(history.back(100), "home.com");
}
