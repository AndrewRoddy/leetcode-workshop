use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::intersect(vec![1, 2, 2, 1], vec![2, 2])), sorted(vec![2, 2]));
    assert_eq!(sorted(Solution::intersect(vec![4, 9, 5], vec![9, 4, 9, 8, 4])), sorted(vec![4, 9]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::intersect(vec![1], vec![2])), sorted(Vec::<i32>::new()));
    assert_eq!(sorted(Solution::intersect(vec![3], vec![3])), sorted(vec![3]));
    assert_eq!(sorted(Solution::intersect(vec![1, 1, 1], vec![1, 1])), sorted(vec![1, 1]));
    assert_eq!(sorted(Solution::intersect(vec![10, 2, 10], vec![10, 10, 2])), sorted(vec![2, 10, 10]));
}
