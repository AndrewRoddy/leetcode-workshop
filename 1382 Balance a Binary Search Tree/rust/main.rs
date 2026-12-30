mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree, tree_string};

struct Solution;

impl Solution {
    pub fn balance_bst(root: Option<Rc<RefCell<TreeNode>>>) -> Option<Rc<RefCell<TreeNode>>> {
        // code here
        None
    }
}

fn main() {
    println!("{}", tree_string(&Solution::balance_bst(make_tree("[1,null,2,null,3,null,4]"))));
}

#[cfg(test)]
mod tests;
