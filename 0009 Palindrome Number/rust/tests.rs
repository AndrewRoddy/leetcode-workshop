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
