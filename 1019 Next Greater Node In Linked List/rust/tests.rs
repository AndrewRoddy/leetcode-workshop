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

#[test]
fn more_edges() {
    assert_eq!(Solution::next_larger_nodes(make_list(&[1, 7, 5, 1, 9, 2, 5, 1])), vec![7, 9, 9, 9, 0, 5, 0, 0]);
    assert_eq!(Solution::next_larger_nodes(make_list(&[5, 1, 3, 6])), vec![6, 3, 6, 0]); // The 3 isn't bigger than the 5
}

#[test]
fn biggest() {
    // 10,000 nodes, the most LeetCode allows. Only the last one is bigger than the rest
    // Tests get a small stack, and just freeing a list this long can overflow it
    let checks = || {
        let values: Vec<i32> = (0..10000).map(|i| if i == 9999 { 20000 } else { 10000 - i }).collect();
        let expected: Vec<i32> = (0..10000).map(|i| if i == 9999 { 0 } else { 20000 }).collect();
        // assert_eq would print both in full
        assert!(Solution::next_larger_nodes(make_list(&values)) == expected);
    };
    std::thread::Builder::new().stack_size(256 * 1024 * 1024).spawn(checks).unwrap().join().unwrap();
}
