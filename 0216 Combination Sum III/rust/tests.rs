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
    assert_eq!(sorted(Solution::combination_sum3(3, 7)), sorted(vec![vec![1, 2, 4]]));
    assert_eq!(sorted(Solution::combination_sum3(3, 9)), sorted(vec![vec![1, 2, 6], vec![1, 3, 5], vec![2, 3, 4]]));
    assert_eq!(sorted(Solution::combination_sum3(4, 1)), sorted(Vec::<Vec<i32>>::new()));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::combination_sum3(9, 45)), sorted(vec![vec![1, 2, 3, 4, 5, 6, 7, 8, 9]])); // Uses every number
    assert_eq!(sorted(Solution::combination_sum3(2, 18)), sorted(Vec::<Vec<i32>>::new())); // Can't use 9 twice
    assert_eq!(sorted(Solution::combination_sum3(2, 17)), sorted(vec![vec![8, 9]]));
}
