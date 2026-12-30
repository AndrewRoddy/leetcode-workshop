use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::max_profit(vec![7, 1, 5, 3, 6, 4]), 7);
    assert_eq!(Solution::max_profit(vec![1, 2, 3, 4, 5]), 4);
    assert_eq!(Solution::max_profit(vec![7, 6, 4, 3, 1]), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_profit(vec![5]), 0);
    assert_eq!(Solution::max_profit(vec![3, 3, 3]), 0);
    assert_eq!(Solution::max_profit(vec![1, 9, 1, 9]), 16);
}
