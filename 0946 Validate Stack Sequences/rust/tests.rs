use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3, 4, 5], vec![4, 5, 3, 2, 1]), true);
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3, 4, 5], vec![4, 3, 5, 1, 2]), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::validate_stack_sequences(vec![0], vec![0]), true);
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3], vec![1, 2, 3]), true); // Pop right after each push
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3], vec![3, 1, 2]), false);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2], vec![2, 1]), true);
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3, 4], vec![2, 4, 3, 1]), true);
    assert_eq!(Solution::validate_stack_sequences(vec![1, 2, 3, 4], vec![4, 1, 2, 3]), false);
    assert_eq!(Solution::validate_stack_sequences(vec![2, 1, 0], vec![1, 2, 0]), true);
}

#[test]
fn biggest() {
    // 1000 numbers, the most LeetCode allows, popped in the opposite order
    let pushed: Vec<i32> = (0..1000).collect();
    let popped: Vec<i32> = (0..1000).map(|i| 999 - i).collect();
    assert_eq!(Solution::validate_stack_sequences(pushed, popped), true);
}

#[test]
fn biggest_wrong_order() {
    // After popping the 999, the 998 has to come before the 0
    let pushed: Vec<i32> = (0..1000).collect();
    let popped: Vec<i32> = (0..1000).map(|i| if i == 0 { 999 } else { i - 1 }).collect();
    assert_eq!(Solution::validate_stack_sequences(pushed, popped), false);
}
