use crate::Solution;
use crate::tree::{make_tree, tree_string};

#[test]
fn examples() {
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[4,1,6,0,2,5,7,null,null,null,3,null,null,null,8]"))), "[30,36,21,36,35,26,15,null,null,null,33,null,null,null,8]");
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[0,null,1]"))), "[1,null,1]");
}

#[test]
fn edges() {
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[]"))), "[]");
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[3,2,4,1]"))), "[7,9,4,10]");
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[-1,-3,2]"))), "[1,-2,2]"); // Negative numbers
}
