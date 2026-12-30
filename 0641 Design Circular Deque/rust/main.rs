struct MyCircularDeque {
    // fields here
}

impl MyCircularDeque {
    fn new(k: i32) -> Self {
        // code here
        Self {}
    }

    fn insert_front(&mut self, value: i32) -> bool {
        // code here
        false
    }

    fn insert_last(&mut self, value: i32) -> bool {
        // code here
        false
    }

    fn delete_front(&mut self) -> bool {
        // code here
        false
    }

    fn delete_last(&mut self) -> bool {
        // code here
        false
    }

    fn get_front(&self) -> i32 {
        // code here
        0
    }

    fn get_rear(&self) -> i32 {
        // code here
        0
    }

    fn is_empty(&self) -> bool {
        // code here
        false
    }

    fn is_full(&self) -> bool {
        // code here
        false
    }
}

fn main() {
    let mut deque = MyCircularDeque::new(3);
    println!("{}", deque.insert_last(1));
    println!("{}", deque.insert_last(2));
    println!("{}", deque.insert_front(3));
    println!("{}", deque.insert_front(4));
    println!("{}", deque.get_rear());
    println!("{}", deque.is_full());
    println!("{}", deque.delete_last());
    println!("{}", deque.insert_front(4));
    println!("{}", deque.get_front());
}

#[cfg(test)]
mod tests;
