use crate::Trie;

#[test]
fn examples() {
    let mut trie = Trie::new();
    trie.insert("apple".to_string());
    assert_eq!(trie.search("apple".to_string()), true);
    assert_eq!(trie.search("app".to_string()), false);
    assert_eq!(trie.starts_with("app".to_string()), true);
    trie.insert("app".to_string());
    assert_eq!(trie.search("app".to_string()), true);
}

#[test]
fn empty_trie() {
    let mut trie = Trie::new();
    assert_eq!(trie.search("a".to_string()), false);
    assert_eq!(trie.starts_with("a".to_string()), false);
}

#[test]
fn shared_letters() {
    let mut trie = Trie::new();
    trie.insert("car".to_string());
    trie.insert("cat".to_string());
    trie.insert("dog".to_string());
    assert_eq!(trie.search("cat".to_string()), true);
    assert_eq!(trie.search("cats".to_string()), false);
    assert_eq!(trie.starts_with("ca".to_string()), true);
    assert_eq!(trie.starts_with("cart".to_string()), false);
    assert_eq!(trie.starts_with("dog".to_string()), true); // A whole word counts
}
