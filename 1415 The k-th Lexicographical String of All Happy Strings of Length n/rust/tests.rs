use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::get_happy_string(1, 3), "c");
    assert_eq!(Solution::get_happy_string(1, 4), "");
    assert_eq!(Solution::get_happy_string(3, 9), "cab");
}

#[test]
fn edges() {
    assert_eq!(Solution::get_happy_string(1, 1), "a");
    assert_eq!(Solution::get_happy_string(2, 7), ""); // Just past the last one
    assert_eq!(Solution::get_happy_string(2, 6), "cb"); // The last one
    assert_eq!(Solution::get_happy_string(10, 100), "abacbabacb");
}

#[test]
fn more_edges() {
    assert_eq!(Solution::get_happy_string(3, 1), "aba");
    assert_eq!(Solution::get_happy_string(3, 12), "cbc"); // The last one
    assert_eq!(Solution::get_happy_string(3, 13), ""); // Just past the last one
    assert_eq!(Solution::get_happy_string(3, 5), "bab"); // The first one that starts with b
    assert_eq!(Solution::get_happy_string(10, 1), "ababababab");
}
