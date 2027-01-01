use crate::Solution;

/// The answer can be in any order, so sort before comparing
fn sorted<T: Ord>(mut items: Vec<T>) -> Vec<T> {
    items.sort();
    items
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::letter_case_permutation("a1b2".to_string())), sorted(vec!["a1b2", "a1B2", "A1b2", "A1B2"]));
    assert_eq!(sorted(Solution::letter_case_permutation("3z4".to_string())), sorted(vec!["3z4", "3Z4"]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::letter_case_permutation("12345".to_string())), sorted(vec!["12345"])); // No letters
    assert_eq!(sorted(Solution::letter_case_permutation("C".to_string())), sorted(vec!["c", "C"]));
    assert_eq!(sorted(Solution::letter_case_permutation("Ab".to_string())), sorted(vec!["ab", "aB", "Ab", "AB"]));
}

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::letter_case_permutation("Z9z".to_string())), sorted(vec!["Z9Z", "Z9z", "z9Z", "z9z"]));
    assert_eq!(sorted(Solution::letter_case_permutation("abc".to_string())), sorted(vec!["ABC", "ABc", "AbC", "Abc", "aBC", "aBc", "abC", "abc"]));
    assert_eq!(sorted(Solution::letter_case_permutation("0".to_string())), sorted(vec!["0"]));
}
