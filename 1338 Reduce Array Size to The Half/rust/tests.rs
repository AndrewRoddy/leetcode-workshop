use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_set_size(vec![3, 3, 3, 3, 5, 5, 5, 2, 2, 7]), 2);
    assert_eq!(Solution::min_set_size(vec![7, 7, 7, 7, 7, 7]), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_set_size(vec![1, 9]), 1);
    assert_eq!(Solution::min_set_size(vec![1, 2, 3, 4, 5, 6]), 3); // All different
    assert_eq!(Solution::min_set_size(vec![1, 1, 2, 3]), 1); // Exactly half
}

#[test]
fn more_edges() {
    assert_eq!(Solution::min_set_size(vec![1, 1, 2, 2, 3, 3, 4, 4, 5, 6]), 3);
    assert_eq!(Solution::min_set_size(vec![9, 77, 63, 22, 92, 9, 14, 54, 8, 38, 18, 19, 38, 68, 58, 19]), 5);
    assert_eq!(Solution::min_set_size(vec![1, 2, 2, 2]), 1); // The most common isn't first
}

#[test]
fn biggest() {
    // 100,000 numbers, the most LeetCode allows. All different
    let arr: Vec<i32> = (0..100000).map(|i| i + 1).collect();
    assert_eq!(Solution::min_set_size(arr), 50000);
}

#[test]
fn biggest_pairs() {
    let arr: Vec<i32> = (0..100000).map(|i| i / 2 + 1).collect();
    assert_eq!(Solution::min_set_size(arr), 25000);
}
