use crate::Solution;
use crate::tree::make_tree;

/// Each group can be in any order, so sort before comparing
fn sorted<T: Ord>(mut groups: Vec<Vec<T>>) -> Vec<Vec<T>> {
    for group in &mut groups {
        group.sort();
    }
    groups
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1,2,3,4,5]"))), sorted(vec![vec![4, 5, 3], vec![2], vec![1]]));
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1]"))), sorted(vec![vec![1]]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1,2,null,3]"))), sorted(vec![vec![3], vec![2], vec![1]]));
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1,2,3]"))), sorted(vec![vec![2, 3], vec![1]]));
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1,2,3,null,4,null,null,5]"))), sorted(vec![vec![5, 3], vec![4], vec![2], vec![1]]));
}

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::find_leaves(make_tree("[1,2,3,4,5,null,null,6]"))), sorted(vec![vec![6, 5, 3], vec![4], vec![2], vec![1]])); // 5 and 3 are leaves, even though 6 is further down
}

#[test]
fn biggest() {
    // 100 nodes in one long chain, the most LeetCode allows
    let mut values = "0".to_string();
    for i in 1..100 {
        values += &format!(",null,{i}");
    }
    let expected: Vec<Vec<i32>> = (0..100).map(|i| vec![99 - i]).collect();
    assert_eq!(sorted(Solution::find_leaves(make_tree(&values))), sorted(expected));
}
