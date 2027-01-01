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

#[test]
fn more_edges() {
    assert_eq!(Solution::max_profit(vec![1, 5, 4, 9], 2), 6); // Better to keep it than to pay the fee twice
    assert_eq!(Solution::max_profit(vec![1, 4, 6, 2, 8, 3, 10, 14], 3), 13);
    assert_eq!(Solution::max_profit(vec![2, 1, 4, 4, 2, 3, 2, 5, 1, 2], 1), 4);
}

#[test]
fn biggest() {
    // 50,000 prices, the most LeetCode allows. 25,000 trades make 49,997 each
    let prices: Vec<i32> = (0..50000).map(|i| if i % 2 == 0 { 1 } else { 49999 }).collect();
    assert_eq!(Solution::max_profit(prices, 1), 1249925000);
}

#[test]
fn biggest_climbing() {
    // One trade, from the first day to the last
    let prices: Vec<i32> = (0..49999).map(|i| i + 1).collect();
    assert_eq!(Solution::max_profit(prices, 9), 49989);
}
