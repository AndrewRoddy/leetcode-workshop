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
