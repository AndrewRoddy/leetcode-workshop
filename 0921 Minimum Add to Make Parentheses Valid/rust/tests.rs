use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_add_to_make_valid("())".to_string()), 1);
    assert_eq!(Solution::min_add_to_make_valid("(((".to_string()), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_add_to_make_valid("()".to_string()), 0);
    assert_eq!(Solution::min_add_to_make_valid(")(".to_string()), 2); // Even, but in the wrong order
    assert_eq!(Solution::min_add_to_make_valid("()))((".to_string()), 4);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::min_add_to_make_valid("(()".to_string()), 1);
    assert_eq!(Solution::min_add_to_make_valid("())(".to_string()), 2);
    assert_eq!(Solution::min_add_to_make_valid("))((".to_string()), 4);
    assert_eq!(Solution::min_add_to_make_valid("(())()".to_string()), 0);
}

#[test]
fn biggest() {
    // 1000 brackets, the most LeetCode allows
    let s = [")".repeat(500), "(".repeat(500)].concat();
    assert_eq!(Solution::min_add_to_make_valid(s), 1000);
}

#[test]
fn biggest_valid() {
    let s = ["(".repeat(500), ")".repeat(500)].concat();
    assert_eq!(Solution::min_add_to_make_valid(s), 0);
}
