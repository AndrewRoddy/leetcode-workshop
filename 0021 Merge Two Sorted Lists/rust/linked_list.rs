#![allow(dead_code)]

/// LeetCode's linked list node
#[derive(PartialEq, Eq, Clone, Debug)]
pub struct ListNode {
    pub val: i32,
    pub next: Option<Box<ListNode>>,
}

impl ListNode {
    #[inline]
    pub fn new(val: i32) -> Self {
        ListNode { next: None, val }
    }
}

pub fn make_list(values: &[i32]) -> Option<Box<ListNode>> {
    let mut head = None;
    for &val in values.iter().rev() {
        head = Some(Box::new(ListNode { val, next: head }));
    }
    head
}

pub fn list_values(head: &Option<Box<ListNode>>) -> Vec<i32> {
    let mut values = vec![];
    let mut next = head;
    while let Some(node) = next {
        values.push(node.val);
        next = &node.next;
    }
    values
}
