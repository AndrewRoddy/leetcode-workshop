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

#[test]
fn more_edges() {
    assert_eq!(Solution::check_powers_of_three(3), true);
    assert_eq!(Solution::check_powers_of_three(4), true); // 1 + 3
    assert_eq!(Solution::check_powers_of_three(5), false);
    assert_eq!(Solution::check_powers_of_three(4782970), true); // 3^14 + 1
    assert_eq!(Solution::check_powers_of_three(4782971), false); // 3^14 + 1 + 1
    assert_eq!(Solution::check_powers_of_three(7174453), true); // Every power from 1 to 3^14
    assert_eq!(Solution::check_powers_of_three(9565938), false); // 3^14 twice
}
