use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::inorder_traversal(make_tree("[1,null,2,3]")), vec![1, 3, 2]);
    assert_eq!(Solution::inorder_traversal(make_tree("[]")), Vec::<i32>::new());
    assert_eq!(Solution::inorder_traversal(make_tree("[1]")), vec![1]);
}

#[test]
fn edges() {
    assert_eq!(Solution::inorder_traversal(make_tree("[4,2,6,1,3,5,7]")), vec![1, 2, 3, 4, 5, 6, 7]); // A search tree comes out sorted
    assert_eq!(Solution::inorder_traversal(make_tree("[3,2,null,1]")), vec![1, 2, 3]);
    assert_eq!(Solution::inorder_traversal(make_tree("[1,1,1]")), vec![1, 1, 1]);
}
