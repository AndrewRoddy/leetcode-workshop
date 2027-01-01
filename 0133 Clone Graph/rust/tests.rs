use crate::{Node, Solution};
use std::cell::RefCell;
use std::collections::HashMap;
use std::rc::Rc;

/// Builds a graph from LeetCode's format, and returns every node in order
fn make_graph(neighbors: &[Vec<i32>]) -> Vec<Rc<RefCell<Node>>> {
    let nodes: Vec<_> = (1..=neighbors.len() as i32).map(Node::new).collect();
    for (node, values) in nodes.iter().zip(neighbors) {
        node.borrow_mut().neighbors = values.iter().map(|value| nodes[*value as usize - 1].clone()).collect();
    }
    nodes
}

/// The copy has to be connected the same way, without using any of the original nodes
fn check(neighbors: Vec<Vec<i32>>) {
    let nodes = make_graph(&neighbors);
    let copy = Solution::clone_graph(nodes.first().cloned());
    if nodes.is_empty() {
        assert!(copy.is_none());
        return;
    }

    let copy = copy.expect("Returned None");
    assert_eq!(copy.borrow().val, 1);
    let mut found = HashMap::from([(1, copy.clone())]);
    let mut to_check = vec![copy];
    while let Some(node) = to_check.pop() {
        assert!(!nodes.iter().any(|original| Rc::ptr_eq(original, &node)), "Used an original node");
        let node = node.borrow();
        let values: Vec<i32> = node.neighbors.iter().map(|neighbor| neighbor.borrow().val).collect();
        assert_eq!(values, neighbors[node.val as usize - 1]);
        for (value, neighbor) in values.iter().zip(&node.neighbors) {
            let first = found.entry(*value).or_insert_with(|| {
                to_check.push(neighbor.clone());
                neighbor.clone()
            });
            assert!(Rc::ptr_eq(first, neighbor), "Copied the same node twice");
        }
    }
    assert_eq!(found.len(), nodes.len());
}

#[test]
fn examples() {
    check(vec![vec![2, 4], vec![1, 3], vec![2, 4], vec![1, 3]]);
    check(vec![vec![]]); // One node with no neighbors
    check(vec![]); // No nodes
}

#[test]
fn edges() {
    check(vec![vec![2], vec![1]]);
    check(vec![vec![2, 3], vec![1, 3], vec![1, 2]]);
    check(vec![vec![2], vec![1, 3], vec![2, 4], vec![3]]); // A line
}

#[test]
fn more_edges() {
    check(vec![vec![2, 3, 4], vec![1], vec![1], vec![1]]); // All connected to the first one
}

#[test]
fn biggest() {
    // 100 nodes in one big circle, the most LeetCode allows
    let node: Vec<Vec<i32>> = (0..100).map(|i| vec![(i + 99) % 100 + 1, (i + 1) % 100 + 1]).collect();
    check(node);
}
