use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::sum_numbers(make_tree("[1,2,3]")), 25);
    assert_eq!(Solution::sum_numbers(make_tree("[4,9,0,5,1]")), 1026);
}

#[test]
fn edges() {
    assert_eq!(Solution::sum_numbers(make_tree("[0]")), 0);
    assert_eq!(Solution::sum_numbers(make_tree("[7]")), 7);
    assert_eq!(Solution::sum_numbers(make_tree("[0,1]")), 1); // Starts with a 0
    assert_eq!(Solution::sum_numbers(make_tree("[1,2,null,3,null,4]")), 1234);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::sum_numbers(make_tree("[1,0]")), 10);
    assert_eq!(Solution::sum_numbers(make_tree("[1,0,0]")), 20);
    assert_eq!(Solution::sum_numbers(make_tree("[1,null,5,9]")), 159);
    assert_eq!(Solution::sum_numbers(make_tree("[0,0,0]")), 0);
}

#[test]
fn long_chain() {
    let mut values = "1".to_string();
    for i in 1..9 {
        values += &format!(",null,{}", i + 1);
    }
    assert_eq!(Solution::sum_numbers(make_tree(&values)), 123456789);
}

#[test]
fn full_tree() {
    // 32 leaves, and each one makes 111111
    let values = (0..63).map(|i| (1).to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(Solution::sum_numbers(make_tree(&values)), 3555552);
}
