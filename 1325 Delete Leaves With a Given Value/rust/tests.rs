use crate::Solution;
use crate::tree::{make_tree, tree_string};

#[test]
fn examples() {
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,2,3,2,null,2,4]"), 2)), "[1,null,3,null,4]");
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,3,3,3,2]"), 3)), "[1,3,null,null,2]");
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,2,null,2,null,2]"), 2)), "[1]");
}

#[test]
fn edges() {
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,1,1]"), 1)), "[]"); // Everything is deleted
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,2,3]"), 1)), "[1,2,3]"); // The 1 isn't a leaf
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[5]"), 4)), "[5]");
}

#[test]
fn more_edges() {
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[1,2,2,2,2,2,2]"), 2)), "[1]"); // Both sides disappear
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree("[2,2,2,2,3]"), 2)), "[2,2,null,null,3]"); // The 3 keeps its parents
}

#[test]
fn long_chain() {
    // Every 2 becomes a leaf once the one below it is gone
    let mut values = "1".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", if i == 0 { 1 } else { 2 });
    }
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree(&values), 2)), "[1]");
}

#[test]
fn full_tree() {
    let values = (0..1023).map(|i| (7).to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(tree_string(&Solution::remove_leaf_nodes(make_tree(&values), 7)), "[]");
}
