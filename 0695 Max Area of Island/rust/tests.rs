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
