use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::count_negatives(vec![vec![4, 3, 2, -1], vec![3, 2, 1, -1], vec![1, 1, -1, -2], vec![-1, -1, -2, -3]]), 8);
    assert_eq!(Solution::count_negatives(vec![vec![3, 2], vec![1, 0]]), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::count_negatives(vec![vec![-1]]), 1);
    assert_eq!(Solution::count_negatives(vec![vec![0]]), 0);
    assert_eq!(Solution::count_negatives(vec![vec![5, 1, 0, -5]]), 1); // One row
    assert_eq!(Solution::count_negatives(vec![vec![2], vec![-1], vec![-1]]), 2); // One column
    assert_eq!(Solution::count_negatives(vec![vec![-1, -2], vec![-3, -4]]), 4);
}

#[test]
fn biggest() {
    // 100 by 100, the most LeetCode allows. Row 0 has no negatives, row 1 has one, and so on
    let grid = (0..100).map(|row| (0..100).map(|column| 99 - row - column).collect()).collect();
    assert_eq!(Solution::count_negatives(grid), 4950);
    assert_eq!(Solution::count_negatives(vec![vec![-100; 100]; 100]), 10000);
}
