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

/// Returns the height, or None if any node is unbalanced
fn height(root: &Tree) -> Option<i32> {
    let Some(node) = root else { return Some(0) };
    let left = height(&node.borrow().left)?;
    let right = height(&node.borrow().right)?;
    if (left - right).abs() > 1 { None } else { Some(1 + left.max(right)) }
}

/// Any balanced tree works, as long as it has the right values in order
fn is_valid(root: &Tree, expected: Vec<i32>) -> bool {
    let mut values = vec![];
    inorder(root, &mut values);
    values == expected && height(root).is_some()
}

#[test]
fn examples() {
    assert!(is_valid(&Solution::balance_bst(make_tree("[1,null,2,null,3,null,4]")), vec![1, 2, 3, 4]));
    assert!(is_valid(&Solution::balance_bst(make_tree("[2,1,3]")), vec![1, 2, 3]));
}

#[test]
fn edges() {
    assert!(is_valid(&Solution::balance_bst(make_tree("[1]")), vec![1]));
    assert!(is_valid(&Solution::balance_bst(make_tree("[5,4,null,3,null,2,null,1]")), vec![1, 2, 3, 4, 5]));
    assert!(is_valid(&Solution::balance_bst(make_tree("[1,null,7,2,null,null,6,3,null,null,5,4]")), vec![1, 2, 3, 4, 5, 6, 7])); // Zigzags down
}

#[test]
fn more_edges() {
    assert!(is_valid(&Solution::balance_bst(make_tree("[4,3,null,2,null,1]")), vec![1, 2, 3, 4]));
}

#[test]
fn long_chain() {
    let mut values = "1".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", i + 1);
    }
    let expected: Vec<i32> = (0..1000).map(|i| i + 1).collect();
    assert!(is_valid(&Solution::balance_bst(make_tree(&values)), expected));
}

#[test]
fn long_chain_left() {
    let mut values = "1000".to_string();
    for i in 1..1000 {
        values += &format!(",{},null", 1000 - i);
    }
    let expected: Vec<i32> = (0..1000).map(|i| i + 1).collect();
    assert!(is_valid(&Solution::balance_bst(make_tree(&values)), expected));
}
