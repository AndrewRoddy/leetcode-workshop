use crate::Solution;
use crate::linked_list::make_list;

#[test]
fn examples() {
    assert_eq!(Solution::next_larger_nodes(make_list(&[2, 1, 5])), vec![5, 5, 0]);
    assert_eq!(Solution::next_larger_nodes(make_list(&[2, 7, 4, 3, 5])), vec![7, 0, 5, 5, 0]);
}

#[test]
fn edges() {
    assert_eq!(Solution::next_larger_nodes(make_list(&[1])), vec![0]);
    assert_eq!(Solution::next_larger_nodes(make_list(&[3, 3, 3])), vec![0, 0, 0]); // Equal is not larger
    assert_eq!(Solution::next_larger_nodes(make_list(&[1, 2, 3])), vec![2, 3, 0]);
    assert_eq!(Solution::next_larger_nodes(make_list(&[3, 2, 1])), vec![0, 0, 0]);
}
