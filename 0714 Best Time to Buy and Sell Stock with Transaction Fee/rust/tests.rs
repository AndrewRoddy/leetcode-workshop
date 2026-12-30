use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::max_profit(vec![1, 3, 2, 8, 4, 9], 2), 8);
    assert_eq!(Solution::max_profit(vec![1, 3, 7, 5, 10, 3], 3), 6);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_profit(vec![5], 1), 0);
    assert_eq!(Solution::max_profit(vec![9, 5, 1], 0), 0); // Only goes down
    assert_eq!(Solution::max_profit(vec![1, 3], 5), 0); // The fee costs too much
    assert_eq!(Solution::max_profit(vec![1, 2, 1, 2], 0), 2);
}
