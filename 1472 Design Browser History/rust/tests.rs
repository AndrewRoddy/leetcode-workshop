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
