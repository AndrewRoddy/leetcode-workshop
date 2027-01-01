use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![1, 2], vec![3], vec![3], vec![]])), sorted(vec![vec![0, 1, 3], vec![0, 2, 3]]));
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![4, 3, 1], vec![3, 2, 4], vec![3], vec![4], vec![]])), sorted(vec![vec![0, 4], vec![0, 3, 4], vec![0, 1, 3, 4], vec![0, 1, 2, 3, 4], vec![0, 1, 4]]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![1], vec![]])), sorted(vec![vec![0, 1]]));
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![1], vec![], vec![]])), sorted(Vec::<Vec<i32>>::new())); // Can't reach the end
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![1, 2, 3], vec![2], vec![3], vec![]])), sorted(vec![vec![0, 1, 2, 3], vec![0, 2, 3], vec![0, 3]]));
}

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![2], vec![], vec![1]])), sorted(vec![vec![0, 2]])); // The path ends at 2, even though 2 leads to 1
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![2], vec![2], vec![]])), sorted(vec![vec![0, 2]]));
    assert_eq!(sorted(Solution::all_paths_source_target(vec![vec![1, 2], vec![3], vec![3], vec![4], vec![]])), sorted(vec![vec![0, 1, 3, 4], vec![0, 2, 3, 4]]));
}
