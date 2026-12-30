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
