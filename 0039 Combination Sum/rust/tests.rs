use crate::Solution;

/// The answer can be in any order, inside and out, so sort before comparing
fn sorted<T: Ord>(mut groups: Vec<Vec<T>>) -> Vec<Vec<T>> {
    for group in &mut groups {
        group.sort();
    }
    groups.sort();
    groups
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::combination_sum(vec![2, 3, 6, 7], 7)), sorted(vec![vec![2, 2, 3], vec![7]]));
    assert_eq!(sorted(Solution::combination_sum(vec![2, 3, 5], 8)), sorted(vec![vec![2, 2, 2, 2], vec![2, 3, 3], vec![3, 5]]));
    assert_eq!(sorted(Solution::combination_sum(vec![2], 1)), sorted(Vec::<Vec<i32>>::new()));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::combination_sum(vec![5], 5)), sorted(vec![vec![5]]));
    assert_eq!(sorted(Solution::combination_sum(vec![7, 3, 2], 7)), sorted(vec![vec![2, 2, 3], vec![7]])); // The candidates aren't always sorted
    assert_eq!(sorted(Solution::combination_sum(vec![4, 6], 9)), sorted(Vec::<Vec<i32>>::new()));
}
