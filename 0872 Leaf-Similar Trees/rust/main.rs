mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn leaf_similar(root1: Option<Rc<RefCell<TreeNode>>>, root2: Option<Rc<RefCell<TreeNode>>>) -> bool {
        // code here
        false
    }
}

fn main() {
    println!("{}", Solution::leaf_similar(make_tree("[3,5,1,6,2,9,8,null,null,7,4]"), make_tree("[3,5,1,6,7,4,2,null,null,null,null,null,null,9,8]")));
}

#[cfg(test)]
mod tests;
