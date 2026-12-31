mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree, tree_string};

struct Solution;

impl Solution {
    pub fn convert_bst(root: Option<Rc<RefCell<TreeNode>>>) -> Option<Rc<RefCell<TreeNode>>> {
        // code here
        None
    }
}

fn main() {
    println!("{}", tree_string(&Solution::convert_bst(make_tree("[4,1,6,0,2,5,7,null,null,null,3,null,null,null,8]"))));
}

#[cfg(test)]
mod tests;
