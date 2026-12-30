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
