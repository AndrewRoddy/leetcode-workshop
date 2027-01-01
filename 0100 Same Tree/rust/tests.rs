use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,3]"), make_tree("[1,2,3]")), true);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2]"), make_tree("[1,null,2]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,1]"), make_tree("[1,1,2]")), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_same_tree(make_tree("[]"), make_tree("[]")), true);
    assert_eq!(Solution::is_same_tree(make_tree("[]"), make_tree("[0]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1]"), make_tree("[1,2]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,3,null,4]"), make_tree("[1,2,3,null,5]")), false); // Only the last node differs
}

#[test]
fn more_edges() {
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,null,3]"), make_tree("[1,2,null,null,3]")), false); // Same values, but the 3 is on the other side
}

#[test]
fn biggest() {
    // 100 nodes in one long chain, the most LeetCode allows
    let mut values1 = "0".to_string();
    for i in 1..100 {
        values1 += &format!(",null,{i}");
    }
    let mut values2 = "0".to_string();
    for i in 1..100 {
        values2 += &format!(",null,{i}");
    }
    assert_eq!(Solution::is_same_tree(make_tree(&values1), make_tree(&values2)), true);
}

#[test]
fn mirrored() {
    // The same values, but on opposite sides
    let mut values1 = "0".to_string();
    for i in 1..100 {
        values1 += &format!(",{i},null");
    }
    let mut values2 = "0".to_string();
    for i in 1..100 {
        values2 += &format!(",null,{i}");
    }
    assert_eq!(Solution::is_same_tree(make_tree(&values1), make_tree(&values2)), false);
}
