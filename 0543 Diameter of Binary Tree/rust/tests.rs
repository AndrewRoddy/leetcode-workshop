use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1,2,3,4,5]")), 3);
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1,2]")), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1]")), 0);
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1,null,2,null,3]")), 2);
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1,2,null,3,4,5,null,null,6,7,null,null,8]")), 6); // The longest path misses the root
}
