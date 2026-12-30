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
