use crate::Solution;

#[test]
fn examples() {
    assert!(["lee(t(c)o)de", "lee(t(c)ode)", "lee(t(co)de)"].contains(&Solution::min_remove_to_make_valid("lee(t(c)o)de)".to_string()).as_str()));
    assert!(["ab(c)d"].contains(&Solution::min_remove_to_make_valid("a)b(c)d".to_string()).as_str()));
    assert!([""].contains(&Solution::min_remove_to_make_valid("))((".to_string()).as_str()));
}

#[test]
fn edges() {
    assert!(["abc"].contains(&Solution::min_remove_to_make_valid("abc".to_string()).as_str()));
    assert!(["(a(bc)d)", "(ab(c)d)", "a(b(c)d)"].contains(&Solution::min_remove_to_make_valid("(a(b(c)d)".to_string()).as_str()));
    assert!(["a"].contains(&Solution::min_remove_to_make_valid(")a(".to_string()).as_str()));
}

#[test]
fn more_edges() {
    assert!(["()()"].contains(&Solution::min_remove_to_make_valid("())()(((".to_string()).as_str()));
    assert!([""].contains(&Solution::min_remove_to_make_valid("(".to_string()).as_str()));
    assert!(["a(b)c"].contains(&Solution::min_remove_to_make_valid("a(b)c".to_string()).as_str())); // Nothing to remove
    assert!(["(a)"].contains(&Solution::min_remove_to_make_valid("((a)".to_string()).as_str()));
}

#[test]
fn biggest() {
    // 100,000 brackets, the most LeetCode allows. None of them match
    let s = [")".repeat(50000), "(".repeat(50000)].concat();
    assert!([""].contains(&Solution::min_remove_to_make_valid(s).as_str()));
}

#[test]
fn biggest_mixed() {
    // Only the letter in the middle is left
    let s = [")".repeat(50000), "x".to_string(), "(".repeat(49999)].concat();
    assert!(["x"].contains(&Solution::min_remove_to_make_valid(s).as_str()));
}
