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

#[test]
fn more_edges() {
    assert_eq!(Solution::score_of_parentheses("(())()".to_string()), 3);
    assert_eq!(Solution::score_of_parentheses("((()()))".to_string()), 8);
    assert_eq!(Solution::score_of_parentheses("()(())(()())".to_string()), 7);
}

#[test]
fn deepest() {
    // 50 brackets, the most LeetCode allows. Doubles 24 times
    let s = ["(".repeat(25), ")".repeat(25)].concat();
    assert_eq!(Solution::score_of_parentheses(s), 16777216);
}

#[test]
fn widest() {
    let s = "()".repeat(25);
    assert_eq!(Solution::score_of_parentheses(s), 25);
}
