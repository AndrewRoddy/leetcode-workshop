use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,0,1,0,1,0,1]")), 22);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[0]")), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1]")), 1);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,1]")), 3); // Only one leaf
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,null,0]")), 2);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[0,1,0,null,1]")), 3); // Starts with a 0
}

#[test]
fn big() {
    // 31 ones in a row is the biggest number that fits in 32 bits
    assert_eq!(Solution::sum_root_to_leaf(make_tree(&["1"; 31].join(",null,"))), 2147483647);

    // A full tree of 511 nodes, with 0 on the left and 1 on the right. The leaves are 256 to 511 in binary
    let full: Vec<String> = (1..=511).map(|i| (i % 2).to_string()).collect();
    assert_eq!(Solution::sum_root_to_leaf(make_tree(&full.join(","))), 98176);
}
