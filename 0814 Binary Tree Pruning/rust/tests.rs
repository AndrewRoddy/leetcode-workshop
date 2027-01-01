use crate::Solution;
use crate::tree::{make_tree, tree_string};

#[test]
fn examples() {
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[1,null,0,0,1]"))), "[1,null,0,null,1]");
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[1,0,1,0,0,0,1]"))), "[1,null,1,null,1]");
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[1,1,0,1,1,0,1,0]"))), "[1,1,0,1,1,null,1]");
}

#[test]
fn edges() {
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[0]"))), "[]"); // Nothing is left
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[0,0,0]"))), "[]");
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[1]"))), "[1]");
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[0,null,1]"))), "[0,null,1]");
}

#[test]
fn more_edges() {
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[1,0,0,0,0,0,0]"))), "[1]");
    assert_eq!(tree_string(&Solution::prune_tree(make_tree("[0,0,0,0,1]"))), "[0,0,null,null,1]"); // The 1 keeps its parents
}

#[test]
fn biggest() {
    // 200 nodes in one long chain, the most LeetCode allows
    let mut values = "1".to_string();
    for i in 1..200 {
        values += &format!(",null,{}", if i == 0 { 1 } else { 0 });
    }
    assert_eq!(tree_string(&Solution::prune_tree(make_tree(&values))), "[1]");
}

#[test]
fn biggest_kept() {
    // The 1 at the end keeps everything
    let mut values = "0".to_string();
    for i in 1..200 {
        values += &format!(",null,{}", if i == 199 { 1 } else { 0 });
    }
    let mut expected = "0".to_string();
    for i in 1..200 {
        expected += &format!(",null,{}", if i == 199 { 1 } else { 0 });
    }
    assert_eq!(tree_string(&Solution::prune_tree(make_tree(&values))), format!("[{expected}]"));
}
