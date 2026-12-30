use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::max_sum_after_partitioning(vec![1, 15, 7, 9, 2, 5, 10], 3), 84);
    assert_eq!(Solution::max_sum_after_partitioning(vec![1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4), 83);
    assert_eq!(Solution::max_sum_after_partitioning(vec![1], 1), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_sum_after_partitioning(vec![3, 1, 2], 1), 6); // Nothing can change
    assert_eq!(Solution::max_sum_after_partitioning(vec![1, 2, 9], 3), 27); // One section
    assert_eq!(Solution::max_sum_after_partitioning(vec![0, 0], 2), 0);
}
