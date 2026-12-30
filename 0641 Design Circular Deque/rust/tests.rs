use crate::MyCircularDeque;

#[test]
fn examples() {
    let mut deque = MyCircularDeque::new(3);
    assert_eq!(deque.insert_last(1), true);
    assert_eq!(deque.insert_last(2), true);
    assert_eq!(deque.insert_front(3), true);
    assert_eq!(deque.insert_front(4), false);
    assert_eq!(deque.get_rear(), 2);
    assert_eq!(deque.is_full(), true);
    assert_eq!(deque.delete_last(), true);
    assert_eq!(deque.insert_front(4), true);
    assert_eq!(deque.get_front(), 4);
}

#[test]
fn empty() {
    let mut deque = MyCircularDeque::new(2);
    assert_eq!(deque.is_empty(), true);
    assert_eq!(deque.is_full(), false);
    assert_eq!(deque.get_front(), -1);
    assert_eq!(deque.get_rear(), -1);
    assert_eq!(deque.delete_front(), false);
    assert_eq!(deque.delete_last(), false);
}

#[test]
fn wraps_around() {
    let mut deque = MyCircularDeque::new(2);
    assert_eq!(deque.insert_last(1), true);
    assert_eq!(deque.insert_last(2), true);
    assert_eq!(deque.delete_front(), true);
    assert_eq!(deque.insert_last(3), true);
    assert_eq!(deque.get_front(), 2);
    assert_eq!(deque.get_rear(), 3);
    assert_eq!(deque.insert_last(4), false);
    assert_eq!(deque.delete_front(), true);
    assert_eq!(deque.delete_front(), true);
    assert_eq!(deque.is_empty(), true);
}
