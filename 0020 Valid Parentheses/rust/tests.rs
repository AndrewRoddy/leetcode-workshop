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

#[test]
fn more_edges() {
    assert_eq!(Solution::is_valid("){".to_string()), false);
    assert_eq!(Solution::is_valid("}{".to_string()), false); // One of each, in the wrong order
    assert_eq!(Solution::is_valid("()]".to_string()), false); // An extra one at the end
    assert_eq!(Solution::is_valid("[({})]".to_string()), true);
    assert_eq!(Solution::is_valid("(()".to_string()), false);
}

#[test]
fn biggest() {
    // 10,000 brackets, the most LeetCode allows
    let s = ["(".repeat(5000), ")".repeat(5000)].concat();
    assert_eq!(Solution::is_valid(s), true);
}

#[test]
fn biggest_wrong_end() {
    // Only the last bracket is wrong
    let s = ["(".repeat(5000), ")".repeat(4999), "]".to_string()].concat();
    assert_eq!(Solution::is_valid(s), false);
}
