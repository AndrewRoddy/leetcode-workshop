struct OrderedStream {
    // fields here
}

impl OrderedStream {
    fn new(n: i32) -> Self {
        // code here
        Self {}
    }

    fn insert(&mut self, id_key: i32, value: String) -> Vec<String> {
        // code here
        vec![]
    }
}

fn main() {
    let mut stream = OrderedStream::new(5);
    println!("{:?}", stream.insert(3, "ccccc".to_string()));
    println!("{:?}", stream.insert(1, "aaaaa".to_string()));
    println!("{:?}", stream.insert(2, "bbbbb".to_string()));
    println!("{:?}", stream.insert(5, "eeeee".to_string()));
    println!("{:?}", stream.insert(4, "ddddd".to_string()));
}

#[cfg(test)]
mod tests;
