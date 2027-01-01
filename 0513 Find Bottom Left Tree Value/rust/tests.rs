use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::find_bottom_left_value(make_tree("[2,1,3]")), 1);
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,2,3,4,null,5,6,null,null,7]")), 7);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_bottom_left_value(make_tree("[-1]")), -1);
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,null,2]")), 2); // Only a right side
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,2,3,null,4,5]")), 4);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,2,3,4,null,null,5,null,null,6]")), 6); // The deepest is on the right side
    assert_eq!(Solution::find_bottom_left_value(make_tree("[5,4,6,3,null,null,7]")), 3);
    assert_eq!(Solution::find_bottom_left_value(make_tree("[0,null,-1]")), -1);
}

#[test]
fn big() {
    // A full tree with 13 levels
    let values = (0..8191).map(|i| i.to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(Solution::find_bottom_left_value(make_tree(&values)), 4095);
}

#[test]
fn long_chain() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{i}");
    }
    assert_eq!(Solution::find_bottom_left_value(make_tree(&values)), 999);
}
