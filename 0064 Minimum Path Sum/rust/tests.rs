use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_path_sum(vec![vec![1, 3, 1], vec![1, 5, 1], vec![4, 2, 1]]), 7);
    assert_eq!(Solution::min_path_sum(vec![vec![1, 2, 3], vec![4, 5, 6]]), 12);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_path_sum(vec![vec![5]]), 5);
    assert_eq!(Solution::min_path_sum(vec![vec![1, 2, 3]]), 6); // One row
    assert_eq!(Solution::min_path_sum(vec![vec![1], vec![2], vec![3]]), 6); // One column
    assert_eq!(Solution::min_path_sum(vec![vec![1, 1, 9], vec![9, 1, 9], vec![9, 1, 1]]), 5);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::min_path_sum(vec![vec![1, 2, 1], vec![1, 9, 1], vec![1, 9, 1]]), 6); // Down looks better at first
    assert_eq!(Solution::min_path_sum(vec![vec![0, 0], vec![0, 0]]), 0);
    assert_eq!(Solution::min_path_sum(vec![vec![1, 2], vec![1, 1]]), 3);
}

#[test]
fn biggest() {
    // 200 by 200, the most LeetCode allows. Too slow without saving earlier answers
    let grid = vec![vec![1; 200]; 200];
    assert_eq!(Solution::min_path_sum(grid), 399);
}
