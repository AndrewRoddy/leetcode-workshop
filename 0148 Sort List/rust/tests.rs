use crate::Solution;
use crate::linked_list::{list_values, make_list};

#[test]
fn examples() {
    assert_eq!(list_values(&Solution::sort_list(make_list(&[4, 2, 1, 3]))), vec![1, 2, 3, 4]);
    assert_eq!(list_values(&Solution::sort_list(make_list(&[-1, 5, 3, 4, 0]))), vec![-1, 0, 3, 4, 5]);
    assert_eq!(list_values(&Solution::sort_list(make_list(&[]))), Vec::<i32>::new());
}

#[test]
fn edges() {
    assert_eq!(list_values(&Solution::sort_list(make_list(&[1]))), vec![1]);
    assert_eq!(list_values(&Solution::sort_list(make_list(&[2, 1]))), vec![1, 2]);
    assert_eq!(list_values(&Solution::sort_list(make_list(&[3, 1, 3, 1, 2]))), vec![1, 1, 2, 3, 3]); // Repeats
    assert_eq!(list_values(&Solution::sort_list(make_list(&[5, 4, 3, 2, 1]))), vec![1, 2, 3, 4, 5]);
}

#[test]
fn more_edges() {
    assert_eq!(list_values(&Solution::sort_list(make_list(&[0, -1, 0, -2]))), vec![-2, -1, 0, 0]);
    assert_eq!(list_values(&Solution::sort_list(make_list(&[1, 2, 3]))), vec![1, 2, 3]); // Already sorted
}

#[test]
fn biggest() {
    // 50,000 nodes, the most LeetCode allows, in the opposite order
    // Comparing every pair takes over a billion steps
    // Tests get a small stack, and just freeing a list this long can overflow it
    let checks = || {
        let values: Vec<i32> = (0..50000).map(|i| 50000 - i).collect();
        let expected: Vec<i32> = (0..50000).map(|i| i + 1).collect();
        // assert_eq would print both in full
        assert!(list_values(&Solution::sort_list(make_list(&values))) == expected);
    };
    std::thread::Builder::new().stack_size(256 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}

#[test]
fn biggest_repeats() {
    // Only five different numbers
    // Tests get a small stack, and just freeing a list this long can overflow it
    let checks = || {
        let values: Vec<i32> = (0..50000).map(|i| i % 5).collect();
        let expected: Vec<i32> = (0..50000).map(|i| i / 10000).collect();
        // assert_eq would print both in full
        assert!(list_values(&Solution::sort_list(make_list(&values))) == expected);
    };
    std::thread::Builder::new().stack_size(256 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}
