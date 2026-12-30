use crate::Solution;
use crate::linked_list::make_list;

#[test]
fn examples() {
    assert_eq!(Solution::is_palindrome(make_list(&[1, 2, 2, 1])), true);
    assert_eq!(Solution::is_palindrome(make_list(&[1, 2])), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_palindrome(make_list(&[1])), true);
    assert_eq!(Solution::is_palindrome(make_list(&[1, 2, 1])), true);
    assert_eq!(Solution::is_palindrome(make_list(&[1, 2, 3, 1])), false);
    assert_eq!(Solution::is_palindrome(make_list(&[1, 1, 2, 1])), false);
}
