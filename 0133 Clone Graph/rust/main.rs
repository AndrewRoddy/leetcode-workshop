use std::cell::RefCell;
use std::rc::Rc;

struct Solution;

/// LeetCode doesn't offer this question in Rust, so this is the closest match to its node
pub struct Node {
    pub val: i32,
    pub neighbors: Vec<Rc<RefCell<Node>>>,
}

impl Node {
    pub fn new(val: i32) -> Rc<RefCell<Self>> {
        Rc::new(RefCell::new(Node { val, neighbors: vec![] }))
    }
}

impl Solution {
    pub fn clone_graph(node: Option<Rc<RefCell<Node>>>) -> Option<Rc<RefCell<Node>>> {
        // code here
        None
    }
}

fn main() {
    let one = Node::new(1);
    let two = Node::new(2);
    one.borrow_mut().neighbors.push(two.clone());
    two.borrow_mut().neighbors.push(one.clone());

    match Solution::clone_graph(Some(one)) {
        Some(copy) => println!("{} is next to {}", copy.borrow().val, copy.borrow().neighbors[0].borrow().val),
        None => println!("None"),
    }
}

#[cfg(test)]
mod tests;
