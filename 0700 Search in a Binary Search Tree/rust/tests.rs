use crate::Solution;
use crate::tree::{make_tree, tree_string};

#[test]
fn examples() {
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 2)), "[2,1,3]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 5)), "[]");
}

#[test]
fn edges() {
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[1]"), 1)), "[1]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[1]"), 2)), "[]");
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 4)), "[4,2,7,1,3]"); // The root itself
    assert_eq!(tree_string(&Solution::search_bst(make_tree("[10,5,15,null,8,12]"), 12)), "[12]");
}

#[test]
fn biggest() {
    // 5000 nodes in one long chain to the right, the most LeetCode allows
    let values: Vec<String> = (1..=5000).map(|i| i.to_string()).collect();
    let chain = values.join(",null,");

    // Tests get a small stack, and just freeing a chain this long can overflow it
    let checks = move || {
        assert_eq!(tree_string(&Solution::search_bst(make_tree(&chain), 5000)), "[5000]");
        assert_eq!(tree_string(&Solution::search_bst(make_tree(&chain), 5001)), "[]");
    };
    std::thread::Builder::new().stack_size(64 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}
