use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::fraction_addition("-1/2+1/2".to_string()), "0/1");
    assert_eq!(Solution::fraction_addition("-1/2+1/2+1/3".to_string()), "1/3");
    assert_eq!(Solution::fraction_addition("1/3-1/2".to_string()), "-1/6");
}

#[test]
fn edges() {
    assert_eq!(Solution::fraction_addition("5/3+1/3".to_string()), "2/1"); // A whole number
    assert_eq!(Solution::fraction_addition("7/10".to_string()), "7/10");
    assert_eq!(Solution::fraction_addition("-1/10-9/10".to_string()), "-1/1"); // Two digits
    assert_eq!(Solution::fraction_addition("1/2+1/3+1/4".to_string()), "13/12");
}
