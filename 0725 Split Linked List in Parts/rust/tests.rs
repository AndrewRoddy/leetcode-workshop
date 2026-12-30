use crate::Solution;
use crate::linked_list::{list_values, make_list};

#[test]
fn examples() {
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3]), 5).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1], vec![2], vec![3], Vec::<i32>::new(), Vec::<i32>::new()]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3, 4, 5, 6, 7, 8, 9, 10]), 3).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1, 2, 3, 4], vec![5, 6, 7], vec![8, 9, 10]]);
}

#[test]
fn edges() {
    assert_eq!(Solution::split_list_to_parts(make_list(&[]), 2).iter().map(list_values).collect::<Vec<_>>(), vec![Vec::<i32>::new(), Vec::<i32>::new()]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3]), 1).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1, 2, 3]]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3, 4]), 2).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1, 2], vec![3, 4]]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3, 4, 5]), 3).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1, 2], vec![3, 4], vec![5]]);
}
