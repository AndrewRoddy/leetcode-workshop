use crate::Solution;
use crate::tree::{TreeNode, make_tree};
use std::cell::RefCell;
use std::rc::Rc;

type Tree = Option<Rc<RefCell<TreeNode>>>;

fn inorder(root: &Tree, values: &mut Vec<i32>) {
    if let Some(node) = root {
        inorder(&node.borrow().left, values);
        values.push(node.borrow().val);
        inorder(&node.borrow().right, values);
    }
}

/// Any tree works, as long as it has the right values in order
fn is_valid(root: &Tree, expected: Vec<i32>) -> bool {
    let mut values = vec![];
    inorder(root, &mut values);
    values == expected
}

#[test]
fn examples() {
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[4,2,7,1,3]"), 5), vec![1, 2, 3, 4, 5, 7]));
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[40,20,60,10,30,50,70]"), 25), vec![10, 20, 25, 30, 40, 50, 60, 70]));
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[]"), 5), vec![5]));
}

#[test]
fn edges() {
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[1]"), 2), vec![1, 2]));
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[5,3,8]"), -4), vec![-4, 3, 5, 8])); // New smallest
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[5,3,8]"), 100), vec![3, 5, 8, 100])); // New largest
}

#[test]
fn more_edges() {
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[5,3,8,2,4,7,9]"), 6), vec![2, 3, 4, 5, 6, 7, 8, 9]));
    assert!(is_valid(&Solution::insert_into_bst(make_tree("[100,50]"), 75), vec![50, 75, 100]));
}

#[test]
fn long_chain() {
    // Every even number, so 999 goes in the middle
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", i * 2);
    }
    let expected: Vec<i32> = (0..1001).map(|i| if i < 500 { i * 2 } else { if i == 500 { 999 } else { i * 2 - 2 } }).collect();
    assert!(is_valid(&Solution::insert_into_bst(make_tree(&values), 999), expected));
}
