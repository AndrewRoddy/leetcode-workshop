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

#[test]
fn more_edges() {
    assert_eq!(Solution::is_palindrome(make_list(&[1, 2, 1, 2])), false); // The halves match, but not backwards
    assert_eq!(Solution::is_palindrome(make_list(&[1, 0, 0])), false);
    assert_eq!(Solution::is_palindrome(make_list(&[1, 0, 2])), false);
}

#[test]
fn biggest() {
    // 100,000 nodes, the most LeetCode allows
    // Tests get a small stack, and just freeing a list this long can overflow it
    let checks = || {
        let values: Vec<i32> = (0..100000).map(|i| if i < 50000 { i % 10 } else { (99999 - i) % 10 }).collect();
        assert_eq!(Solution::is_palindrome(make_list(&values)), true);
    };
    std::thread::Builder::new().stack_size(256 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}

#[test]
fn one_different() {
    // Only the last node is different
    // Tests get a small stack, and just freeing a list this long can overflow it
    let checks = || {
        let values: Vec<i32> = (0..100000).map(|i| if i == 99999 { 1 } else { 0 }).collect();
        assert_eq!(Solution::is_palindrome(make_list(&values)), false);
    };
    std::thread::Builder::new().stack_size(256 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}
