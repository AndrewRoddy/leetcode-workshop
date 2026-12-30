use crate::Solution;
use crate::tree::{TreeNode, make_tree};
use std::cell::RefCell;
use std::rc::Rc;

fn find_node(root: &Option<Rc<RefCell<TreeNode>>>, value: i32) -> Option<Rc<RefCell<TreeNode>>> {
    let node = root.as_ref()?;
    if node.borrow().val == value {
        return root.clone();
    }
    find_node(&node.borrow().left, value).or_else(|| find_node(&node.borrow().right, value))
}

/// target has to be a node from the tree, so this finds it by value.
/// The answer can be in any order, so it is sorted too.
fn run(values: &str, target: i32, k: i32) -> Vec<i32> {
    let root = make_tree(values);
    let target = find_node(&root, target);
    let mut result = Solution::distance_k(root, target, k);
    result.sort();
    result
}

#[test]
fn examples() {
    assert_eq!(run("[3,5,1,6,2,0,8,null,null,7,4]", 5, 2), vec![1, 4, 7]);
    assert_eq!(run("[1]", 1, 3), Vec::<i32>::new());
}

#[test]
fn edges() {
    assert_eq!(run("[3,5,1,6,2,0,8,null,null,7,4]", 5, 0), vec![5]); // Zero steps away is the node itself
    assert_eq!(run("[3,5,1,6,2,0,8,null,null,7,4]", 7, 3), vec![3, 6]);
    assert_eq!(run("[0,1,null,3,2]", 2, 1), vec![1]);
    assert_eq!(run("[1,2,null,3]", 1, 2), vec![3]);
}
