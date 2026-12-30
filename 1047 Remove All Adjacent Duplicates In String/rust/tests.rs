use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::remove_duplicates("abbaca".to_string()), "ca");
    assert_eq!(Solution::remove_duplicates("azxxzy".to_string()), "ay");
}

#[test]
fn edges() {
    assert_eq!(Solution::remove_duplicates("a".to_string()), "a");
    assert_eq!(Solution::remove_duplicates("aa".to_string()), "");
    assert_eq!(Solution::remove_duplicates("aaa".to_string()), "a"); // Only two are removed at a time
    assert_eq!(Solution::remove_duplicates("abccba".to_string()), "");
    assert_eq!(Solution::remove_duplicates("abc".to_string()), "abc");
}
