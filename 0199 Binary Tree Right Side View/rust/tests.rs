use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,null,5,null,4]")), vec![1, 3, 4]);
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,4,null,null,null,5]")), vec![1, 3, 4, 5]);
    assert_eq!(Solution::right_side_view(make_tree("[1,null,3]")), vec![1, 3]);
    assert_eq!(Solution::right_side_view(make_tree("[]")), Vec::<i32>::new());
}

#[test]
fn edges() {
    assert_eq!(Solution::right_side_view(make_tree("[1,2]")), vec![1, 2]);
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,4,5]")), vec![1, 3, 5]);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,null,5,null,null,6]")), vec![1, 3, 5, 6]); // The left side goes deeper
    assert_eq!(Solution::right_side_view(make_tree("[1,2,null,null,3]")), vec![1, 2, 3]);
}

#[test]
fn biggest() {
    // 100 nodes going down the left side, the most LeetCode allows
    let mut values = "0".to_string();
    for i in 1..100 {
        values += &format!(",{i},null");
    }
    let expected: Vec<i32> = (0..100).collect();
    assert_eq!(Solution::right_side_view(make_tree(&values)), expected);
}
