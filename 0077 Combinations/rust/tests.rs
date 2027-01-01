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

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::combine(2, 1)), sorted(vec![vec![1], vec![2]]));
    assert_eq!(sorted(Solution::combine(6, 5)), sorted(vec![vec![1, 2, 3, 4, 5], vec![1, 2, 3, 4, 6], vec![1, 2, 3, 5, 6], vec![1, 2, 4, 5, 6], vec![1, 3, 4, 5, 6], vec![2, 3, 4, 5, 6]]));
    assert_eq!(sorted(Solution::combine(20, 20)), sorted(vec![vec![1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20]])); // All of them
    assert_eq!(sorted(Solution::combine(20, 1)), sorted(vec![vec![1], vec![2], vec![3], vec![4], vec![5], vec![6], vec![7], vec![8], vec![9], vec![10], vec![11], vec![12], vec![13], vec![14], vec![15], vec![16], vec![17], vec![18], vec![19], vec![20]]));
}
