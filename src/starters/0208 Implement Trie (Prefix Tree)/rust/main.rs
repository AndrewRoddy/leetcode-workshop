struct Trie {
    // fields here
}

impl Trie {
    fn new() -> Self {
        // code here
        Self {}
    }

    fn insert(&mut self, word: String) {
        // code here
    }

    fn search(&self, word: String) -> bool {
        // code here
        false
    }

    fn starts_with(&self, prefix: String) -> bool {
        // code here
        false
    }
}

fn main() {
    let mut trie = Trie::new();
    trie.insert("apple".to_string());
    println!("{}", trie.search("apple".to_string()));
    println!("{}", trie.search("app".to_string()));
    println!("{}", trie.starts_with("app".to_string()));
    trie.insert("app".to_string());
    println!("{}", trie.search("app".to_string()));
}

#[cfg(test)]
mod tests;
