use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::is_subsequence("abc".to_string(), "ahbgdc".to_string()), true);
    assert_eq!(Solution::is_subsequence("axc".to_string(), "ahbgdc".to_string()), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_subsequence("".to_string(), "abc".to_string()), true);
    assert_eq!(Solution::is_subsequence("a".to_string(), "".to_string()), false);
    assert_eq!(Solution::is_subsequence("".to_string(), "".to_string()), true);
    assert_eq!(Solution::is_subsequence("acb".to_string(), "ahbgdc".to_string()), false); // Right letters, wrong order
    assert_eq!(Solution::is_subsequence("aa".to_string(), "a".to_string()), false);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::is_subsequence("aaa".to_string(), "aabaa".to_string()), true);
    assert_eq!(Solution::is_subsequence("aaaaa".to_string(), "aabaa".to_string()), false); // One a short
    assert_eq!(Solution::is_subsequence("b".to_string(), "abc".to_string()), true);
    assert_eq!(Solution::is_subsequence("abc".to_string(), "abcd".to_string()), true);
}

#[test]
fn biggest() {
    // The longest strings LeetCode allows
    let s = ["a".repeat(50), "b".repeat(50)].concat();
    let t = ["a".repeat(5000), "b".repeat(5000)].concat();
    assert_eq!(Solution::is_subsequence(s, t), true);
}

#[test]
fn biggest_wrong_order() {
    let s = ["b".repeat(50), "a".repeat(50)].concat();
    let t = ["a".repeat(5000), "b".repeat(5000)].concat();
    assert_eq!(Solution::is_subsequence(s, t), false);
}
