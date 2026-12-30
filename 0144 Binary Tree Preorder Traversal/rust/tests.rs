use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::preorder_traversal(make_tree("[1,null,2,3]")), vec![1, 2, 3]);
    assert_eq!(Solution::preorder_traversal(make_tree("[]")), Vec::<i32>::new());
    assert_eq!(Solution::preorder_traversal(make_tree("[1]")), vec![1]);
}

#[test]
fn edges() {
    assert_eq!(Solution::preorder_traversal(make_tree("[4,2,6,1,3,5,7]")), vec![4, 2, 1, 3, 6, 5, 7]);
    assert_eq!(Solution::preorder_traversal(make_tree("[3,2,null,1]")), vec![3, 2, 1]);
    assert_eq!(Solution::preorder_traversal(make_tree("[-1,null,-2]")), vec![-1, -2]);
}
