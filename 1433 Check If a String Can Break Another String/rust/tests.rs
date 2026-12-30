use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::check_if_can_break("abc".to_string(), "xya".to_string()), true);
    assert_eq!(Solution::check_if_can_break("abe".to_string(), "acd".to_string()), false);
    assert_eq!(Solution::check_if_can_break("leetcodee".to_string(), "interview".to_string()), true);
}

#[test]
fn edges() {
    assert_eq!(Solution::check_if_can_break("a".to_string(), "a".to_string()), true);
    assert_eq!(Solution::check_if_can_break("z".to_string(), "a".to_string()), true); // s1 breaks s2
    assert_eq!(Solution::check_if_can_break("az".to_string(), "bb".to_string()), false);
}
