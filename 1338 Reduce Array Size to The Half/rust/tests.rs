use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_set_size(vec![3, 3, 3, 3, 5, 5, 5, 2, 2, 7]), 2);
    assert_eq!(Solution::min_set_size(vec![7, 7, 7, 7, 7, 7]), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_set_size(vec![1, 9]), 1);
    assert_eq!(Solution::min_set_size(vec![1, 2, 3, 4, 5, 6]), 3); // All different
    assert_eq!(Solution::min_set_size(vec![1, 1, 2, 3]), 1); // Exactly half
}
