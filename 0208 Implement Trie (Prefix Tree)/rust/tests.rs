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

#[test]
fn middle_of_a_word() {
    let mut trie = Trie::new();
    trie.insert("apple".to_string());
    assert_eq!(trie.starts_with("pple".to_string()), false); // Has to be the start
    assert_eq!(trie.search("pple".to_string()), false);
    assert_eq!(trie.starts_with("apple".to_string()), true);
    assert_eq!(trie.starts_with("apples".to_string()), false);
    trie.insert("apple".to_string());
    assert_eq!(trie.search("apple".to_string()), true);
}

#[test]
fn longest_word() {
    // 2000 letters, the most LeetCode allows
    let mut trie = Trie::new();
    trie.insert("a".repeat(2000));
    assert_eq!(trie.search("a".repeat(2000)), true);
    assert_eq!(trie.search("a".repeat(1999)), false);
    assert_eq!(trie.starts_with("a".repeat(1999)), true);
    assert_eq!(trie.starts_with("a".repeat(1999) + "b"), false);
}
