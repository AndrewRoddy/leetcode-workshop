use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::generate_parenthesis(3)), sorted(vec!["((()))", "(()())", "(())()", "()(())", "()()()"]));
    assert_eq!(sorted(Solution::generate_parenthesis(1)), sorted(vec!["()"]));
}

#[test]
fn two_pairs() {
    assert_eq!(sorted(Solution::generate_parenthesis(2)), sorted(vec!["(())", "()()"]));
}

#[test]
fn four_pairs() {
    assert_eq!(sorted(Solution::generate_parenthesis(4)), sorted(vec!["(((())))", "((()()))", "((())())", "((()))()", "(()(()))", "(()()())", "(()())()", "(())(())", "(())()()", "()((()))", "()(()())", "()(())()", "()()(())", "()()()()"]));
}

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::generate_parenthesis(5)), sorted(vec!["((((()))))", "(((()())))", "(((())()))", "(((()))())", "(((())))()", "((()(())))", "((()()()))", "((()())())", "((()()))()", "((())(()))", "((())()())", "((())())()", "((()))(())", "((()))()()", "(()((())))", "(()(()()))", "(()(())())", "(()(()))()", "(()()(()))", "(()()()())", "(()()())()", "(()())(())", "(()())()()", "(())((()))", "(())(()())", "(())(())()", "(())()(())", "(())()()()", "()(((())))", "()((()()))", "()((())())", "()((()))()", "()(()(()))", "()(()()())", "()(()())()", "()(())(())", "()(())()()", "()()((()))", "()()(()())", "()()(())()", "()()()(())", "()()()()()"]));
}
