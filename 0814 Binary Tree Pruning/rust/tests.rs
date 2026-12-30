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
