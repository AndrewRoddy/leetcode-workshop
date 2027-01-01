use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 5), 2);
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 2), 1);
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 7), 4);
}

#[test]
fn edges() {
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 0), 0); // At the start
    assert_eq!(Solution::search_insert(vec![1], 1), 0);
    assert_eq!(Solution::search_insert(vec![1], 2), 1);
    assert_eq!(Solution::search_insert(vec![-5, -2, 0, 4, 9], 4), 3);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::search_insert(vec![1, 3], 2), 1);
    assert_eq!(Solution::search_insert(vec![1, 3, 5], 1), 0);
    assert_eq!(Solution::search_insert(vec![1, 3, 5], 5), 2);
    assert_eq!(Solution::search_insert(vec![-10000, 10000], 0), 1);
}

#[test]
fn biggest() {
    // 10,000 numbers, the most LeetCode allows
    let nums: Vec<i32> = (0..10000).map(|i| i * 2 - 10000).collect();
    assert_eq!(Solution::search_insert(nums, 9998), 9999);
}

#[test]
fn biggest_missing() {
    // 1 isn't there, but it would go right after the 0
    let nums: Vec<i32> = (0..10000).map(|i| i * 2 - 10000).collect();
    assert_eq!(Solution::search_insert(nums, 1), 5001);
}
