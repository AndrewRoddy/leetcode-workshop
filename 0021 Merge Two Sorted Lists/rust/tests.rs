use crate::Solution;
use crate::linked_list::{list_values, make_list};

#[test]
fn examples() {
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[1, 2, 4]), make_list(&[1, 3, 4]))), vec![1, 1, 2, 3, 4, 4]);
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[]), make_list(&[]))), Vec::<i32>::new());
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[]), make_list(&[0]))), vec![0]);
}

#[test]
fn edges() {
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[5]), make_list(&[]))), vec![5]);
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[1, 2, 3]), make_list(&[4, 5, 6]))), vec![1, 2, 3, 4, 5, 6]);
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[4, 5]), make_list(&[-3, 1]))), vec![-3, 1, 4, 5]);
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[2, 2]), make_list(&[2]))), vec![2, 2, 2]);
}

#[test]
fn more_edges() {
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[-5]), make_list(&[1, 2, 4]))), vec![-5, 1, 2, 4]);
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&[1, 1, 5]), make_list(&[2, 3]))), vec![1, 1, 2, 3, 5]);
}

#[test]
fn biggest() {
    // 50 nodes each, the most LeetCode allows. They take turns
    let values1: Vec<i32> = (0..50).map(|i| i * 2 - 50).collect();
    let values2: Vec<i32> = (0..50).map(|i| i * 2 - 49).collect();
    let expected: Vec<i32> = (0..100).map(|i| i - 50).collect();
    assert_eq!(list_values(&Solution::merge_two_lists(make_list(&values1), make_list(&values2))), expected);
}
