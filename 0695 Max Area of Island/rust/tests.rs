use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 1, 0], vec![0, 1, 0], vec![0, 0, 1]]), 3);
    assert_eq!(Solution::max_area_of_island(vec![vec![0, 0, 0, 0, 0, 0, 0, 0]]), 0);
}

#[test]
fn leetcode_example() {
    assert_eq!(Solution::max_area_of_island(vec![vec![0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0], vec![0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], vec![0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0], vec![0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0], vec![0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0], vec![0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0], vec![0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], vec![0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0]]), 6);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_area_of_island(vec![vec![1]]), 1);
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 1], vec![1, 1]]), 4);
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 1, 1], vec![1, 0, 1], vec![1, 1, 1]]), 8); // A ring
}

#[test]
fn more_edges() {
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 0], vec![0, 1]]), 1); // Corners don't count
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 1, 0, 1, 1, 1]]), 3); // The biggest isn't first
    assert_eq!(Solution::max_area_of_island(vec![vec![1, 0, 1], vec![1, 1, 1]]), 5);
}

#[test]
fn biggest() {
    // 50 by 50, the most LeetCode allows. All one island
    let grid = vec![vec![1; 50]; 50];
    assert_eq!(Solution::max_area_of_island(grid), 2500);
}

#[test]
fn checkerboard() {
    // No island is bigger than one square
    let grid: Vec<Vec<i32>> = (0..50).map(|row| (0..50).map(|column| (row + column) % 2).collect()).collect();
    assert_eq!(Solution::max_area_of_island(grid), 1);
}
