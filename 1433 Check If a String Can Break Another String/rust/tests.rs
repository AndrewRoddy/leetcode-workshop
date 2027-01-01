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

#[test]
fn more_edges() {
    assert_eq!(Solution::check_if_can_break("yopumzgd".to_string(), "pamntyya".to_string()), true);
    assert_eq!(Solution::check_if_can_break("qvzodmpcmcwi".to_string(), "jyzhkdsmmlai".to_string()), false);
    assert_eq!(Solution::check_if_can_break("aab".to_string(), "bba".to_string()), true); // s2 breaks s1
    assert_eq!(Solution::check_if_can_break("abz".to_string(), "bcc".to_string()), false);
}

#[test]
fn biggest() {
    // 100,000 letters, the most LeetCode allows
    let s1 = "ba".repeat(50000);
    let s2 = "cb".repeat(50000);
    assert_eq!(Solution::check_if_can_break(s1, s2), true);
}

#[test]
fn biggest_neither() {
    let s1 = "az".repeat(50000);
    let s2 = "b".repeat(100000);
    assert_eq!(Solution::check_if_can_break(s1, s2), false);
}
