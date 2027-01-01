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

#[test]
fn more_edges() {
    assert_eq!(Solution::unique_paths(100, 1), 1); // One column
    assert_eq!(Solution::unique_paths(2, 2), 2);
    assert_eq!(Solution::unique_paths(7, 3), 28);
    assert_eq!(Solution::unique_paths(23, 12), 193536720);
    assert_eq!(Solution::unique_paths(51, 9), 1916797311); // Close to the limit of 32 bits
}
