use crate::Solution;

/// Returns nums after it was changed in place
fn run(mut nums: Vec<i32>) -> Vec<i32> {
    Solution::move_zeroes(&mut nums);
    nums
}

#[test]
fn examples() {
    assert_eq!(run(vec![0, 1, 0, 3, 12]), vec![1, 3, 12, 0, 0]);
    assert_eq!(run(vec![0]), vec![0]);
}

#[test]
fn edges() {
    assert_eq!(run(vec![1, 2, 3]), vec![1, 2, 3]);
    assert_eq!(run(vec![0, 0, 1]), vec![1, 0, 0]);
    assert_eq!(run(vec![4, 0]), vec![4, 0]);
    assert_eq!(run(vec![-1, 0, -2, 0, -1]), vec![-1, -2, -1, 0, 0]);
}

#[test]
fn more_edges() {
    assert_eq!(run(vec![0, 0]), vec![0, 0]);
    assert_eq!(run(vec![0, 0, 1, 0, 0, 2]), vec![1, 2, 0, 0, 0, 0]); // Several zeros in a row
}

#[test]
fn biggest() {
    // 10,000 numbers, the most LeetCode allows. Every other one is a zero
    let nums: Vec<i32> = (0..10000).map(|i| if i % 2 == 1 { i } else { 0 }).collect();
    let expected: Vec<i32> = (0..10000).map(|i| if i < 5000 { i * 2 + 1 } else { 0 }).collect();
    // assert_eq would print both in full
    assert!(run(nums) == expected);
}
