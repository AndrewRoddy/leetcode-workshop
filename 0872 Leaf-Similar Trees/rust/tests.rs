use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::leaf_similar(make_tree("[3,5,1,6,2,9,8,null,null,7,4]"), make_tree("[3,5,1,6,7,4,2,null,null,null,null,null,null,9,8]")), true);
    assert_eq!(Solution::leaf_similar(make_tree("[1,2,3]"), make_tree("[1,3,2]")), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::leaf_similar(make_tree("[1]"), make_tree("[1]")), true);
    assert_eq!(Solution::leaf_similar(make_tree("[1]"), make_tree("[2]")), false);
    assert_eq!(Solution::leaf_similar(make_tree("[1,2]"), make_tree("[5,null,2]")), true); // Different shapes, same leaf
    assert_eq!(Solution::leaf_similar(make_tree("[1,2,3]"), make_tree("[1,2]")), false); // One has an extra leaf
}

#[test]
fn more_edges() {
    assert_eq!(Solution::leaf_similar(make_tree("[3,1,12]"), make_tree("[3,11,2]")), false); // 1, 12 and 11, 2 look the same when joined together
    assert_eq!(Solution::leaf_similar(make_tree("[1,2,3,4,5]"), make_tree("[1,4,2,null,null,5,3]")), true);
}

#[test]
fn big() {
    // Full trees of 127 nodes, where only the last leaf is different
    let values1 = (0..127).map(|i| i.to_string()).collect::<Vec<_>>().join(",");
    let values2 = (0..127).map(|i| (if i < 126 { i } else { 0 }).to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(Solution::leaf_similar(make_tree(&values1), make_tree(&values2)), false);
}
