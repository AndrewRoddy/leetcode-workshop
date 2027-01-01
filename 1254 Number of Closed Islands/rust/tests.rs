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

#[test]
fn more_edges() {
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1, 1], vec![1, 0, 1, 1], vec![1, 1, 0, 1], vec![1, 1, 1, 1]]), 2); // Corners don't count
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1], vec![1, 1, 1]]), 0);
    assert_eq!(Solution::closed_island(vec![vec![1, 1, 1, 1], vec![1, 0, 0, 1], vec![1, 1, 0, 1], vec![1, 1, 0, 1]]), 0); // Reaches the edge further down
}

#[test]
fn biggest() {
    // 100 by 100, the most LeetCode allows. A checkerboard, where the ones on the edge don't count
    let grid: Vec<Vec<i32>> = (0..100).map(|row| (0..100).map(|column| (row + column) % 2).collect()).collect();
    assert_eq!(Solution::closed_island(grid), 4802);
}
