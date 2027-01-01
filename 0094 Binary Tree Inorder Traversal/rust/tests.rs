use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::inorder_traversal(make_tree("[1,null,2,3]")), vec![1, 3, 2]);
    assert_eq!(Solution::inorder_traversal(make_tree("[1,2,3,4,5,null,8,null,null,6,7,9]")), vec![4, 2, 6, 5, 7, 1, 3, 9, 8]);
    assert_eq!(Solution::inorder_traversal(make_tree("[]")), Vec::<i32>::new());
    assert_eq!(Solution::inorder_traversal(make_tree("[1]")), vec![1]);
}

#[test]
fn edges() {
    assert_eq!(Solution::inorder_traversal(make_tree("[4,2,6,1,3,5,7]")), vec![1, 2, 3, 4, 5, 6, 7]); // A search tree comes out sorted
    assert_eq!(Solution::inorder_traversal(make_tree("[3,2,null,1]")), vec![1, 2, 3]);
    assert_eq!(Solution::inorder_traversal(make_tree("[1,1,1]")), vec![1, 1, 1]);
}

#[test]
fn biggest() {
    // 100 nodes in one long chain, the most LeetCode allows
    let (mut left, mut right) = ("100".to_string(), "1".to_string());
    for i in 1..100 {
        left += &format!(",{},null", 100 - i);
        right += &format!(",null,{}", i + 1);
    }
    assert_eq!(Solution::inorder_traversal(make_tree(&left)), (1..=100).collect::<Vec<_>>());
    assert_eq!(Solution::inorder_traversal(make_tree(&right)), (1..=100).collect::<Vec<_>>());
}
