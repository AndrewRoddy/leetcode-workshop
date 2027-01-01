use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::find_target(make_tree("[5,3,6,2,4,null,7]"), 9), true);
    assert_eq!(Solution::find_target(make_tree("[5,3,6,2,4,null,7]"), 28), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_target(make_tree("[1]"), 2), false); // Can't use the 1 twice
    assert_eq!(Solution::find_target(make_tree("[2,1,3]"), 4), true);
    assert_eq!(Solution::find_target(make_tree("[2,1,3]"), 6), false);
    assert_eq!(Solution::find_target(make_tree("[0,-2,3]"), 1), true);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_target(make_tree("[5,3,8,2,4]"), 6), true); // Both are on the left side
    assert_eq!(Solution::find_target(make_tree("[5,3,8,2,4]"), 16), false); // Can't use the 8 twice
    assert_eq!(Solution::find_target(make_tree("[0,-3,4,-5,-1]"), -6), true);
}

#[test]
fn long_chain() {
    // 998 + 999 works, but there is only one 999
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{i}");
    }
    assert_eq!(Solution::find_target(make_tree(&values), 1997), true);
}

#[test]
fn long_chain_no_match() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{i}");
    }
    assert_eq!(Solution::find_target(make_tree(&values), 1998), false);
}
