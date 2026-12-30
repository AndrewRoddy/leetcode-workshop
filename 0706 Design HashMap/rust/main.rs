struct MyHashMap {
    // fields here
}

impl MyHashMap {
    fn new() -> Self {
        // code here
        Self {}
    }

    fn put(&mut self, key: i32, value: i32) {
        // code here
    }

    fn get(&self, key: i32) -> i32 {
        // code here
        0
    }

    fn remove(&mut self, key: i32) {
        // code here
    }
}

fn main() {
    let mut map = MyHashMap::new();
    map.put(1, 1);
    map.put(2, 2);
    println!("{}", map.get(1));
    println!("{}", map.get(3));
    map.put(2, 1);
    println!("{}", map.get(2));
    map.remove(2);
    println!("{}", map.get(2));
}

#[cfg(test)]
mod tests;
