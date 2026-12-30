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
