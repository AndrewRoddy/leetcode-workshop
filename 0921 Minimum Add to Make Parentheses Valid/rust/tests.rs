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
