use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::k_closest(vec![vec![1, 3], vec![-2, 2]], 1)), sorted(vec![vec![-2, 2]]));
    assert_eq!(sorted(Solution::k_closest(vec![vec![3, 3], vec![5, -1], vec![-2, 4]], 2)), sorted(vec![vec![3, 3], vec![-2, 4]]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::k_closest(vec![vec![0, 0]], 1)), sorted(vec![vec![0, 0]]));
    assert_eq!(sorted(Solution::k_closest(vec![vec![1, 1], vec![2, 2]], 2)), sorted(vec![vec![1, 1], vec![2, 2]])); // All of them
    assert_eq!(sorted(Solution::k_closest(vec![vec![-10, 0], vec![0, 1], vec![5, 5]], 1)), sorted(vec![vec![0, 1]]));
}
