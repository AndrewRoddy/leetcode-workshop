use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::people_aware_of_secret(6, 2, 4), 5);
    assert_eq!(Solution::people_aware_of_secret(4, 1, 3), 6);
}

#[test]
fn share_once() {
    // Everyone shares once then forgets, so only the newest two people know
    assert_eq!(Solution::people_aware_of_secret(5, 1, 2), 2);
}

#[test]
fn nobody_forgets() {
    // Nobody forgets in time, so it doubles every day: 2^(n-1) % (10^9 + 7)
    let mut expected: i64 = 1;
    for _ in 2..=1000 {
        expected = expected * 2 % 1_000_000_007;
    }
    assert_eq!(Solution::people_aware_of_secret(1000, 1, 1000) as i64, expected);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::people_aware_of_secret(2, 1, 2), 2);
    assert_eq!(Solution::people_aware_of_secret(10, 3, 5), 5);
    assert_eq!(Solution::people_aware_of_secret(1000, 500, 1000), 501);
    assert_eq!(Solution::people_aware_of_secret(1000, 1, 2), 2);
}
