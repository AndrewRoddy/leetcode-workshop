use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_operations(vec![1, 2]), 1);
    assert_eq!(Solution::min_operations(vec![5, 5, 5]), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_operations(vec![7]), 0);
    assert_eq!(Solution::min_operations(vec![1, 2, 1]), 1); // First and last match, middle doesn't
    assert_eq!(Solution::min_operations(vec![4, 4, 4, 5]), 1);
}
