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

#[test]
fn more_edges() {
    assert_eq!(tree_string(&Solution::convert_bst(make_tree("[2,0,3,null,1]"))), "[5,6,3,null,6]");
}

#[test]
fn long_chain() {
    let mut values = "1".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", i + 1);
    }
    let mut expected = "500500".to_string();
    for i in 1..1000 {
        expected += &format!(",null,{}", (1001000 - i * (i + 1)) / 2);
    }
    // assert_eq would print both in full
    assert!(tree_string(&Solution::convert_bst(make_tree(&values))) == format!("[{expected}]"));
}
