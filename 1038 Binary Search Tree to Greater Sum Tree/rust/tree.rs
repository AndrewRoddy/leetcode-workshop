#![allow(dead_code)]
use std::cell::RefCell;
use std::collections::VecDeque;
use std::rc::Rc;

/// LeetCode's tree node
#[derive(Debug, PartialEq, Eq)]
pub struct TreeNode {
    pub val: i32,
    pub left: Option<Rc<RefCell<TreeNode>>>,
    pub right: Option<Rc<RefCell<TreeNode>>>,
}

impl TreeNode {
    #[inline]
    pub fn new(val: i32) -> Self {
        TreeNode { val, left: None, right: None }
    }
}

/// Builds a tree from LeetCode's format, like "[4,2,7,null,3]"
pub fn make_tree(text: &str) -> Option<Rc<RefCell<TreeNode>>> {
    let mut nodes = text
        .trim_matches(['[', ']'])
        .split(',')
        .map(|value| value.trim().parse().ok().map(|val| Rc::new(RefCell::new(TreeNode::new(val)))));
    let root = nodes.next()??;
    let mut parents = VecDeque::from([root.clone()]);
    while let Some(parent) = parents.pop_front() {
        let left = nodes.next().flatten();
        let right = nodes.next().flatten();
        parents.extend(left.iter().chain(&right).cloned());
        parent.borrow_mut().left = left;
        parent.borrow_mut().right = right;
    }
    Some(root)
}

/// Turns a tree back into LeetCode's format
pub fn tree_string(root: &Option<Rc<RefCell<TreeNode>>>) -> String {
    let mut values = vec![];
    let mut nodes = VecDeque::from([root.clone()]);
    while let Some(next) = nodes.pop_front() {
        if let Some(node) = next {
            values.push(node.borrow().val.to_string());
            nodes.push_back(node.borrow().left.clone());
            nodes.push_back(node.borrow().right.clone());
        } else {
            values.push("null".to_string());
        }
    }
    while values.last().is_some_and(|value| value == "null") {
        values.pop();
    }
    format!("[{}]", values.join(","))
}
