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

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::k_closest(vec![vec![0, 5], vec![3, 3]], 1)), sorted(vec![vec![3, 3]])); // 3 + 3 is more than 5, but it is still closer
    assert_eq!(sorted(Solution::k_closest(vec![vec![0, 4], vec![3, 3]], 1)), sorted(vec![vec![0, 4]])); // 3 is less than 4, but it is further away
    assert_eq!(sorted(Solution::k_closest(vec![vec![10000, 10000], vec![-9999, -9999], vec![1, -1]], 2)), sorted(vec![vec![-9999, -9999], vec![1, -1]]));
}

#[test]
fn biggest() {
    // 10,000 points, the most LeetCode allows, from furthest to closest
    let points: Vec<Vec<i32>> = (0..10000).map(|i| vec![9999 - i, 0]).collect();
    assert_eq!(sorted(Solution::k_closest(points, 3)), sorted(vec![vec![0, 0], vec![1, 0], vec![2, 0]]));
}
