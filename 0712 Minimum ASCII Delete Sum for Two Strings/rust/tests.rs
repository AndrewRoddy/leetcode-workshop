use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::minimum_delete_sum("sea".to_string(), "eat".to_string()), 231);
    assert_eq!(Solution::minimum_delete_sum("delete".to_string(), "leet".to_string()), 403);
}

#[test]
fn edges() {
    assert_eq!(Solution::minimum_delete_sum("abc".to_string(), "abc".to_string()), 0);
    assert_eq!(Solution::minimum_delete_sum("a".to_string(), "b".to_string()), 195); // Nothing in common
    assert_eq!(Solution::minimum_delete_sum("ab".to_string(), "ba".to_string()), 194); // Keep the b, it costs more
}

#[test]
fn more_edges() {
    assert_eq!(Solution::minimum_delete_sum("a".to_string(), "aa".to_string()), 97);
    assert_eq!(Solution::minimum_delete_sum("abcd".to_string(), "dcba".to_string()), 588); // Keep the d, it costs the most
    assert_eq!(Solution::minimum_delete_sum("ccaccjp".to_string(), "fwosarcwge".to_string()), 1399);
}

#[test]
fn big() {
    // 500 letters each, with nothing in common. Too slow without saving earlier answers
    // LeetCode allows 1000, but that can crash recursive Python solutions on Windows
    let s1 = "a".repeat(500);
    let s2 = "b".repeat(500);
    assert_eq!(Solution::minimum_delete_sum(s1, s2), 97500);
}

#[test]
fn big_shared() {
    // Every a is shared, and nothing else is
    let s1 = "ab".repeat(250);
    let s2 = "ac".repeat(250);
    assert_eq!(Solution::minimum_delete_sum(s1, s2), 49250);
}
