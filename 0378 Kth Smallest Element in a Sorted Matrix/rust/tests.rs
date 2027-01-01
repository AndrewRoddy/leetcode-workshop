use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::kth_smallest(vec![vec![1, 5, 9], vec![10, 11, 13], vec![12, 13, 15]], 8), 13);
    assert_eq!(Solution::kth_smallest(vec![vec![-5]], 1), -5);
}

#[test]
fn edges() {
    assert_eq!(Solution::kth_smallest(vec![vec![1, 2], vec![1, 3]], 2), 1); // A repeat
    assert_eq!(Solution::kth_smallest(vec![vec![1, 2], vec![1, 3]], 4), 3); // The largest
    assert_eq!(Solution::kth_smallest(vec![vec![-9, -4, 0], vec![-7, 2, 5], vec![1, 3, 8]], 5), 1);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::kth_smallest(vec![vec![1, 3, 5], vec![6, 7, 12], vec![11, 14, 14]], 6), 11);
    assert_eq!(Solution::kth_smallest(vec![vec![1, 2, 3], vec![4, 5, 6], vec![7, 8, 9]], 5), 5);
    assert_eq!(Solution::kth_smallest(vec![vec![-1000000000, 0], vec![0, 1000000000]], 4), 1000000000);
}

#[test]
fn biggest() {
    // 300 by 300, the most LeetCode allows. The 299 is on the diagonal, right in the middle
    let matrix: Vec<Vec<i32>> = (0..300).map(|row| (0..300).map(|column| row + column).collect()).collect();
    assert_eq!(Solution::kth_smallest(matrix, 45000), 299);
}

#[test]
fn biggest_last() {
    let matrix: Vec<Vec<i32>> = (0..300).map(|row| (0..300).map(|column| row + column).collect()).collect();
    assert_eq!(Solution::kth_smallest(matrix, 90000), 598);
}
