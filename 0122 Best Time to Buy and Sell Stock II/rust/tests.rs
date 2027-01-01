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

#[test]
fn more_edges() {
    assert_eq!(Solution::max_profit(vec![2, 1, 2, 0, 1]), 2);
    assert_eq!(Solution::max_profit(vec![3, 3, 5, 0, 0, 3, 1, 4]), 8);
    assert_eq!(Solution::max_profit(vec![1, 5, 2, 8]), 10); // Selling in between makes more
}

#[test]
fn biggest() {
    // 30,000 prices, the most LeetCode allows
    let prices: Vec<i32> = (0..30000).map(|i| if i % 2 == 0 { 0 } else { 10000 }).collect();
    assert_eq!(Solution::max_profit(prices), 150000000);
}

#[test]
fn biggest_climbing() {
    // Goes up by 1 every three days
    let prices: Vec<i32> = (0..30000).map(|i| i / 3).collect();
    assert_eq!(Solution::max_profit(prices), 9999);
}
