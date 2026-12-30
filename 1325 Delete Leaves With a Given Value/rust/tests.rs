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
