use crate::Solution;
use crate::tree::{make_tree, tree_string};

#[test]
fn examples() {
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 2)), "[2,1,3]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 5)), "[]");
}

#[test]
fn edges() {
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[1]"), 1)), "[1]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[1]"), 2)), "[]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 4)), "[4,2,7,1,3]"); // The root itself
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[10,5,15,null,8,12]"), 12)), "[12]");
}
