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

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::intersect(vec![1, 2, 2, 3], vec![2, 3, 3])), sorted(vec![2, 3]));
}

#[test]
fn biggest() {
    // 1000 numbers each, the most LeetCode allows, in opposite orders
    let nums1: Vec<i32> = (0..1000).collect();
    let nums2: Vec<i32> = (0..1000).map(|i| 999 - i).collect();
    let expected: Vec<i32> = (0..1000).collect();
    // assert_eq would print both in full
    assert!(sorted(Solution::intersect(nums1, nums2)) == sorted(expected));
}

#[test]
fn many_repeats() {
    // 100 of each digit, and 50 of each digit up to 4
    let nums1: Vec<i32> = (0..1000).map(|i| i % 10).collect();
    let nums2: Vec<i32> = (0..250).map(|i| i % 5).collect();
    let expected: Vec<i32> = (0..250).map(|i| i / 50).collect();
    assert_eq!(sorted(Solution::intersect(nums1, nums2)), sorted(expected));
}
