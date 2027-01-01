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

#[test]
fn more_edges() {
    assert_eq!(Solution::split_list_to_parts(make_list(&[5, 5]), 2).iter().map(list_values).collect::<Vec<_>>(), vec![vec![5], vec![5]]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[1, 2, 3, 4, 5, 6, 7]), 3).iter().map(list_values).collect::<Vec<_>>(), vec![vec![1, 2, 3], vec![4, 5], vec![6, 7]]);
    assert_eq!(Solution::split_list_to_parts(make_list(&[0, 1, 2, 3, 4, 5, 6, 7]), 3).iter().map(list_values).collect::<Vec<_>>(), vec![vec![0, 1, 2], vec![3, 4, 5], vec![6, 7]]);
}

#[test]
fn biggest() {
    // 1000 nodes in 50 parts, the most LeetCode allows
    let values: Vec<i32> = (0..1000).collect();
    let expected: Vec<Vec<i32>> = (0..50).map(|row| (0..20).map(|column| row * 20 + column).collect()).collect();
    // assert_eq would print both in full
    assert!(Solution::split_list_to_parts(make_list(&values), 50).iter().map(list_values).collect::<Vec<_>>() == expected);
}
