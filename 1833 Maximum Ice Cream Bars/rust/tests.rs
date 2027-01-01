use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::max_ice_cream(vec![1, 3, 2, 4, 1], 7), 4);
    assert_eq!(Solution::max_ice_cream(vec![10, 6, 8, 7, 7, 8], 5), 0);
    assert_eq!(Solution::max_ice_cream(vec![1, 6, 3, 1, 2, 5], 20), 6);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_ice_cream(vec![5], 5), 1);
    assert_eq!(Solution::max_ice_cream(vec![5, 1], 5), 1);
    assert_eq!(Solution::max_ice_cream(vec![100000, 100000, 100000], 250000), 2);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::max_ice_cream(vec![3, 3, 3], 8), 2);
    assert_eq!(Solution::max_ice_cream(vec![1, 1, 1, 1], 10), 4); // Coins left over
}

#[test]
fn biggest() {
    // 100,000 bars, the most LeetCode allows, from most to least expensive
    // 1 + 2 + ... + 14141 is exactly 99991011
    let costs: Vec<i32> = (0..100000).map(|i| 100000 - i).collect();
    assert_eq!(Solution::max_ice_cream(costs, 99991011), 14141);
}

#[test]
fn one_coin_short() {
    let costs: Vec<i32> = (0..100000).map(|i| 100000 - i).collect();
    assert_eq!(Solution::max_ice_cream(costs, 99991010), 14140);
}
