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
