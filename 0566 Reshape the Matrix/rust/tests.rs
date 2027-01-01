use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2], vec![3, 4]], 1, 4), vec![vec![1, 2, 3, 4]]);
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2], vec![3, 4]], 2, 4), vec![vec![1, 2], vec![3, 4]]);
}

#[test]
fn edges() {
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2], vec![3, 4]], 4, 1), vec![vec![1], vec![2], vec![3], vec![4]]);
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2, 3], vec![4, 5, 6]], 3, 2), vec![vec![1, 2], vec![3, 4], vec![5, 6]]);
    assert_eq!(Solution::matrix_reshape(vec![vec![7]], 1, 1), vec![vec![7]]);
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2, 3]], 1, 2), vec![vec![1, 2, 3]]); // Too many numbers
}

#[test]
fn more_edges() {
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2], vec![3, 4]], 3, 1), vec![vec![1, 2], vec![3, 4]]); // Too few spots
    assert_eq!(Solution::matrix_reshape(vec![vec![1, 2], vec![3, 4], vec![5, 6]], 2, 3), vec![vec![1, 2, 3], vec![4, 5, 6]]);
}

#[test]
fn biggest() {
    // 100 by 100, the most LeetCode allows
    let mat: Vec<Vec<i32>> = (0..100).map(|row| (0..100).map(|column| (row * 100 + column) % 1000).collect()).collect();
    let expected: Vec<Vec<i32>> = (0..50).map(|row| (0..200).map(|column| (row * 200 + column) % 1000).collect()).collect();
    // assert_eq would print both in full
    assert!(Solution::matrix_reshape(mat, 50, 200) == expected);
}
