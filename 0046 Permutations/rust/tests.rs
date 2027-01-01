use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::permute(vec![1, 2, 3])), sorted(vec![vec![1, 2, 3], vec![1, 3, 2], vec![2, 1, 3], vec![2, 3, 1], vec![3, 1, 2], vec![3, 2, 1]]));
    assert_eq!(sorted(Solution::permute(vec![0, 1])), sorted(vec![vec![0, 1], vec![1, 0]]));
    assert_eq!(sorted(Solution::permute(vec![1])), sorted(vec![vec![1]]));
}

#[test]
fn negatives() {
    assert_eq!(sorted(Solution::permute(vec![-1, 5])), sorted(vec![vec![-1, 5], vec![5, -1]]));
    assert_eq!(sorted(Solution::permute(vec![0, -1, 1])), sorted(vec![vec![0, -1, 1], vec![0, 1, -1], vec![-1, 0, 1], vec![-1, 1, 0], vec![1, 0, -1], vec![1, -1, 0]]));
}

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::permute(vec![1, 2, 3, 4])), sorted(vec![vec![1, 2, 3, 4], vec![1, 2, 4, 3], vec![1, 3, 2, 4], vec![1, 3, 4, 2], vec![1, 4, 2, 3], vec![1, 4, 3, 2], vec![2, 1, 3, 4], vec![2, 1, 4, 3], vec![2, 3, 1, 4], vec![2, 3, 4, 1], vec![2, 4, 1, 3], vec![2, 4, 3, 1], vec![3, 1, 2, 4], vec![3, 1, 4, 2], vec![3, 2, 1, 4], vec![3, 2, 4, 1], vec![3, 4, 1, 2], vec![3, 4, 2, 1], vec![4, 1, 2, 3], vec![4, 1, 3, 2], vec![4, 2, 1, 3], vec![4, 2, 3, 1], vec![4, 3, 1, 2], vec![4, 3, 2, 1]]));
}
