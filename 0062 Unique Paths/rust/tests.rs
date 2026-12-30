use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::unique_paths(3, 7), 28);
    assert_eq!(Solution::unique_paths(3, 2), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::unique_paths(1, 1), 1);
    assert_eq!(Solution::unique_paths(1, 100), 1); // One row
    assert_eq!(Solution::unique_paths(10, 10), 48620);
    assert_eq!(Solution::unique_paths(16, 16), 155117520); // Too slow without saving earlier answers
}
