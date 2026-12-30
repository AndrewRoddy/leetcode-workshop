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
