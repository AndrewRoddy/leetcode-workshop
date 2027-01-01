use crate::Solution;

fn strings(items: &[&str]) -> Vec<String> {
    items.iter().map(|item| item.to_string()).collect()
}

#[test]
fn examples() {
    assert_eq!(Solution::num_unique_emails(strings(&["test.email+alex@leetcode.com", "test.e.mail+bob.cathy@leetcode.com", "testemail+david@lee.tcode.com"])), 2);
    assert_eq!(Solution::num_unique_emails(strings(&["a@leetcode.com", "b@leetcode.com", "c@leetcode.com"])), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::num_unique_emails(strings(&["a@x.com"])), 1);
    assert_eq!(Solution::num_unique_emails(strings(&["a.b@x.com", "ab@x.com", "a.b+c@x.com"])), 1);
    assert_eq!(Solution::num_unique_emails(strings(&["ab@x.y.com", "ab@xy.com"])), 2); // Dots matter in the domain
    assert_eq!(Solution::num_unique_emails(strings(&["a+b+c@x.com", "a+d@x.com"])), 1);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::num_unique_emails(strings(&["a.b.c@x.com", "abc@x.com"])), 1); // More than one dot
    assert_eq!(Solution::num_unique_emails(strings(&["ab@c.com", "a@bc.com"])), 2); // The @ is in a different place
    assert_eq!(Solution::num_unique_emails(strings(&["a+b.c@x.com", "a+@x.com", "a@x.com"])), 1);
}
