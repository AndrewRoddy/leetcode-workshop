mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn distance_k(root: Option<Rc<RefCell<TreeNode>>>, target: Option<Rc<RefCell<TreeNode>>>, k: i32) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    let root = make_tree("[3,5,1,6,2,0,8,null,null,7,4]");
    let target = root.as_ref().unwrap().borrow().left.clone();
    println!("{:?}", Solution::distance_k(root, target, 2));
}

#[cfg(test)]
mod tests;
