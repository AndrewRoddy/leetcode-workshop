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
