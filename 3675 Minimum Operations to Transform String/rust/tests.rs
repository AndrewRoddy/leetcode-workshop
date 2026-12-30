use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_operations("yz".to_string()), 2);
    assert_eq!(Solution::min_operations("a".to_string()), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_operations("aaaaaaaaaa".to_string()), 0);
    assert_eq!(Solution::min_operations("z".to_string()), 1);
    assert_eq!(Solution::min_operations("b".to_string()), 25);
    assert_eq!(Solution::min_operations("zab".to_string()), 25); // Smallest letter isn't first
    assert_eq!(Solution::min_operations("abcz".to_string()), 25);
}
