use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::check_powers_of_three(12), true);
    assert_eq!(Solution::check_powers_of_three(91), true);
    assert_eq!(Solution::check_powers_of_three(21), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::check_powers_of_three(1), true);
    assert_eq!(Solution::check_powers_of_three(2), false); // Would need 1 twice
    assert_eq!(Solution::check_powers_of_three(6), false);
    assert_eq!(Solution::check_powers_of_three(4782969), true); // 3^14
    assert_eq!(Solution::check_powers_of_three(10000000), false);
}
