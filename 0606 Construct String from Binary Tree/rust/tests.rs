use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::tree2str(make_tree("[1,2,3,4]")), "1(2(4))(3)");
    assert_eq!(Solution::tree2str(make_tree("[1,2,3,null,4]")), "1(2()(4))(3)");
}

#[test]
fn edges() {
    assert_eq!(Solution::tree2str(make_tree("[5]")), "5");
    assert_eq!(Solution::tree2str(make_tree("[-1,null,-2]")), "-1()(-2)");
    assert_eq!(Solution::tree2str(make_tree("[1,2]")), "1(2)");
}

#[test]
fn more_edges() {
    assert_eq!(Solution::tree2str(make_tree("[0,null,0]")), "0()(0)"); // A 0 still counts as a node
    assert_eq!(Solution::tree2str(make_tree("[1,2,3,4,5,6,7]")), "1(2(4)(5))(3(6)(7))");
}

#[test]
fn long_chain() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",{},null", 0);
    }
    let expected = ["0(".repeat(999), "0".to_string(), ")".repeat(999)].concat();
    assert_eq!(Solution::tree2str(make_tree(&values)), expected);
}
