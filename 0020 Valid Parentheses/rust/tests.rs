use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::is_valid("()".to_string()), true);
    assert_eq!(Solution::is_valid("()[]{}".to_string()), true);
    assert_eq!(Solution::is_valid("(]".to_string()), false);
    assert_eq!(Solution::is_valid("([])".to_string()), true);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_valid("(".to_string()), false); // Never closed
    assert_eq!(Solution::is_valid(")".to_string()), false);
    assert_eq!(Solution::is_valid("([)]".to_string()), false); // Closed in the wrong order
    assert_eq!(Solution::is_valid("((".to_string()), false);
    assert_eq!(Solution::is_valid("{[()()]}".to_string()), true);
}
