use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 5), 2);
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 2), 1);
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 7), 4);
}

#[test]
fn edges() {
    assert_eq!(Solution::search_insert(vec![1, 3, 5, 6], 0), 0); // At the start
    assert_eq!(Solution::search_insert(vec![1], 1), 0);
    assert_eq!(Solution::search_insert(vec![1], 2), 1);
    assert_eq!(Solution::search_insert(vec![-5, -2, 0, 4, 9], 4), 3);
}
