use crate::Solution;
use crate::linked_list::{list_values, make_list};

#[test]
fn examples() {
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[1, 2, 3, 4]))), vec![2, 1, 4, 3]);
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[]))), Vec::<i32>::new());
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[1]))), vec![1]);
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[1, 2, 3]))), vec![2, 1, 3]);
}

#[test]
fn edges() {
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[1, 2]))), vec![2, 1]);
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[5, 5, 6, 7, 8, 9]))), vec![5, 5, 7, 6, 9, 8]);
}

#[test]
fn more_edges() {
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&[1, 2, 3, 4, 5]))), vec![2, 1, 4, 3, 5]);
}

#[test]
fn biggest() {
    // 100 nodes, the most LeetCode allows
    let values: Vec<i32> = (0..100).collect();
    let expected: Vec<i32> = (0..100).map(|i| if i % 2 == 0 { i + 1 } else { i - 1 }).collect();
    assert_eq!(list_values(&Solution::swap_pairs(make_list(&values))), expected);
}
