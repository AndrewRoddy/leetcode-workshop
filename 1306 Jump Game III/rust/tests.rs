use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::can_reach(vec![4, 2, 3, 0, 3, 1, 2], 5), true);
    assert_eq!(Solution::can_reach(vec![4, 2, 3, 0, 3, 1, 2], 0), true);
    assert_eq!(Solution::can_reach(vec![3, 0, 2, 1, 2], 2), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::can_reach(vec![0], 0), true);
    assert_eq!(Solution::can_reach(vec![1, 1, 1, 1], 0), false); // No zeros
    assert_eq!(Solution::can_reach(vec![2, 1, 1, 0], 0), true);
}
