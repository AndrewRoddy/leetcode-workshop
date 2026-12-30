use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::score_of_parentheses("()".to_string()), 1);
    assert_eq!(Solution::score_of_parentheses("(())".to_string()), 2);
    assert_eq!(Solution::score_of_parentheses("()()".to_string()), 2);
}

#[test]
fn edges() {
    assert_eq!(Solution::score_of_parentheses("(()(()))".to_string()), 6); // 2 * (1 + 2 * 1)
    assert_eq!(Solution::score_of_parentheses("((()))()".to_string()), 5);
    assert_eq!(Solution::score_of_parentheses("(()())".to_string()), 4);
}
