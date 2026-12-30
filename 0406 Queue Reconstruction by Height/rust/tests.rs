use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::reconstruct_queue(vec![vec![7, 0], vec![4, 4], vec![7, 1], vec![5, 0], vec![6, 1], vec![5, 2]]), vec![vec![5, 0], vec![7, 0], vec![5, 2], vec![6, 1], vec![4, 4], vec![7, 1]]);
    assert_eq!(Solution::reconstruct_queue(vec![vec![6, 0], vec![5, 0], vec![4, 0], vec![3, 2], vec![2, 2], vec![1, 4]]), vec![vec![4, 0], vec![5, 0], vec![2, 2], vec![3, 2], vec![1, 4], vec![6, 0]]);
}

#[test]
fn edges() {
    assert_eq!(Solution::reconstruct_queue(vec![vec![3, 0]]), vec![vec![3, 0]]);
    assert_eq!(Solution::reconstruct_queue(vec![vec![5, 1], vec![5, 2], vec![5, 0]]), vec![vec![5, 0], vec![5, 1], vec![5, 2]]); // All the same height
    assert_eq!(Solution::reconstruct_queue(vec![vec![1, 0], vec![2, 0]]), vec![vec![1, 0], vec![2, 0]]);
}
