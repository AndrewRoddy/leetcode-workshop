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
