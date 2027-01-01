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

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::combination_sum3(4, 10)), sorted(vec![vec![1, 2, 3, 4]])); // The smallest four
    assert_eq!(sorted(Solution::combination_sum3(3, 15)), sorted(vec![vec![1, 5, 9], vec![1, 6, 8], vec![2, 4, 9], vec![2, 5, 8], vec![2, 6, 7], vec![3, 4, 8], vec![3, 5, 7], vec![4, 5, 6]]));
    assert_eq!(sorted(Solution::combination_sum3(8, 36)), sorted(vec![vec![1, 2, 3, 4, 5, 6, 7, 8]]));
    assert_eq!(sorted(Solution::combination_sum3(2, 3)), sorted(vec![vec![1, 2]]));
    assert_eq!(sorted(Solution::combination_sum3(9, 44)), sorted(Vec::<Vec<i32>>::new()));
}
