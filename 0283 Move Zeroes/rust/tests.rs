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
