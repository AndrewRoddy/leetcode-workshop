use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::closed_island(vec![vec![0, 0, 1, 0, 0], vec![0, 1, 0, 1, 0], vec![0, 1, 1, 1, 0]]), 1);
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1, 1, 1, 1, 1], vec![1, 0, 0, 0, 0, 0, 1], vec![1, 0, 1, 1, 1, 0, 1], vec![1, 0, 1, 0, 1, 0, 1], vec![1, 0, 1, 1, 1, 0, 1], vec![1, 0, 0, 0, 0, 0, 1], vec![1, 1, 1, 1, 1, 1, 1]]), 2);
}

#[test]
fn leetcode_example() {
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1, 1, 1, 1, 1, 0], vec![1, 0, 0, 0, 0, 1, 1, 0], vec![1, 0, 1, 0, 1, 1, 1, 0], vec![1, 0, 0, 0, 0, 1, 0, 1], vec![1, 1, 1, 1, 1, 1, 1, 0]]), 2);
}

#[test]
fn edges() {
    assert_eq!(Solution::closed_island(vec![vec![0]]), 0); // On the edge
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1], vec![1, 0, 1], vec![1, 1, 1]]), 1);
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1], vec![1, 0, 0], vec![1, 1, 1]]), 0);
}
