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

#[test]
fn biggest() {
    // About 100,000 letters, the most LeetCode allows. Everything between z and y cancels out from the middle
    // Starting over after every removal takes billions of steps
    let text = format!("z{}{}y", "ab".repeat(24999), "ba".repeat(24999));
    assert_eq!(Solution::remove_duplicates(text), "zy");
}
