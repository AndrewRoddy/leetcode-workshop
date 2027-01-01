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

#[test]
fn more_edges() {
    assert_eq!(Solution::diameter_of_binary_tree(make_tree("[1,2,null,3,4,5,null,null,6]")), 4); // The longest path is under the 2
}

#[test]
fn long_chain() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", i % 100);
    }
    assert_eq!(Solution::diameter_of_binary_tree(make_tree(&values)), 999);
}

#[test]
fn full_tree() {
    // 10 levels, so the longest path goes down 9 on each side
    let values = (0..1023).map(|i| (i % 100).to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(Solution::diameter_of_binary_tree(make_tree(&values)), 18);
}
