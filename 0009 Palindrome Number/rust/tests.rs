use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::is_palindrome(121), true);
    assert_eq!(Solution::is_palindrome(-121), false);
    assert_eq!(Solution::is_palindrome(10), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_palindrome(0), true);
    assert_eq!(Solution::is_palindrome(7), true);
    assert_eq!(Solution::is_palindrome(1221), true);
    assert_eq!(Solution::is_palindrome(1231), false);
    assert_eq!(Solution::is_palindrome(i32::MAX), false);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::is_palindrome(1001), true); // Zeros in the middle
    assert_eq!(Solution::is_palindrome(1000021), false);
    assert_eq!(Solution::is_palindrome(1000030001), false);
    assert_eq!(Solution::is_palindrome(2147447412), true); // The biggest palindrome that fits in 32 bits
    assert_eq!(Solution::is_palindrome(1234567899), false); // Doesn't fit in 32 bits once reversed
}
