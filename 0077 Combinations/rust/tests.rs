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
    assert_eq!(sorted(Solution::combine(4, 2)), sorted(vec![vec![1, 2], vec![1, 3], vec![1, 4], vec![2, 3], vec![2, 4], vec![3, 4]]));
    assert_eq!(sorted(Solution::combine(1, 1)), sorted(vec![vec![1]]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::combine(3, 3)), sorted(vec![vec![1, 2, 3]]));
    assert_eq!(sorted(Solution::combine(3, 1)), sorted(vec![vec![1], vec![2], vec![3]]));
    assert_eq!(sorted(Solution::combine(5, 4)), sorted(vec![vec![1, 2, 3, 4], vec![1, 2, 3, 5], vec![1, 2, 4, 5], vec![1, 3, 4, 5], vec![2, 3, 4, 5]]));
}
