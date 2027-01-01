use crate::Solution;

fn strings(items: &[&str]) -> Vec<String> {
    items.iter().map(|item| item.to_string()).collect()
}

#[test]
fn examples() {
    assert_eq!(Solution::longest_common_prefix(strings(&["flower", "flow", "flight"])), "fl");
    assert_eq!(Solution::longest_common_prefix(strings(&["dog", "racecar", "car"])), "");
}

#[test]
fn edges() {
    assert_eq!(Solution::longest_common_prefix(strings(&["alone"])), "alone");
    assert_eq!(Solution::longest_common_prefix(strings(&["", "b"])), "");
    assert_eq!(Solution::longest_common_prefix(strings(&["ab", "a"])), "a"); // The whole second string
    assert_eq!(Solution::longest_common_prefix(strings(&["same", "same", "same"])), "same");
    assert_eq!(Solution::longest_common_prefix(strings(&["cir", "car"])), "c");
}

#[test]
fn more_edges() {
    assert_eq!(Solution::longest_common_prefix(strings(&["xab", "yab"])), ""); // They share an end, not a start
    assert_eq!(Solution::longest_common_prefix(strings(&["abcd", "ab", "abce"])), "ab");
    assert_eq!(Solution::longest_common_prefix(strings(&["abab", "aba", "abc"])), "ab");
    assert_eq!(Solution::longest_common_prefix(strings(&["flower", "flower", "flowed"])), "flowe");
    assert_eq!(Solution::longest_common_prefix(strings(&["a", ""])), "");
}
