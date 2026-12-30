use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::maximum_score(2, 4, 6), 6);
    assert_eq!(Solution::maximum_score(4, 4, 6), 7);
    assert_eq!(Solution::maximum_score(1, 8, 8), 8);
}

#[test]
fn edges() {
    assert_eq!(Solution::maximum_score(1, 1, 1), 1);
    assert_eq!(Solution::maximum_score(1, 1, 100), 2); // One huge pile
    assert_eq!(Solution::maximum_score(100, 1, 1), 2);
    assert_eq!(Solution::maximum_score(100000, 100000, 100000), 150000);
}
