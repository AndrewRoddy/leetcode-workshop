use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::get_kth(12, 15, 2), 13);
    assert_eq!(Solution::get_kth(7, 11, 4), 7);
}

#[test]
fn edges() {
    assert_eq!(Solution::get_kth(1, 1, 1), 1);
    assert_eq!(Solution::get_kth(10, 20, 5), 13);
    assert_eq!(Solution::get_kth(1, 1000, 777), 570);
}
