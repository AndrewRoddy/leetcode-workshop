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

#[test]
fn more_edges() {
    assert_eq!(Solution::max_sum_after_partitioning(vec![10, 9, 3, 2], 2), 30); // Two groups of two
    assert_eq!(Solution::max_sum_after_partitioning(vec![9, 1, 1, 9], 3), 36); // The big ones go at the ends of different groups
}

#[test]
fn biggest() {
    // 500 numbers, the most LeetCode allows. Too slow without saving earlier answers
    let arr: Vec<i32> = (0..500).map(|i| 1000).collect();
    assert_eq!(Solution::max_sum_after_partitioning(arr, 10), 500000);
}

#[test]
fn one_section() {
    // Everything becomes the last number
    let arr: Vec<i32> = (0..500).map(|i| i + 1).collect();
    assert_eq!(Solution::max_sum_after_partitioning(arr, 500), 250000);
}
