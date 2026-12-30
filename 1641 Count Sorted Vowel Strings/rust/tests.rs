use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::count_vowel_strings(1), 5);
    assert_eq!(Solution::count_vowel_strings(2), 15);
    assert_eq!(Solution::count_vowel_strings(33), 66045);
}

#[test]
fn edges() {
    assert_eq!(Solution::count_vowel_strings(3), 35);
    assert_eq!(Solution::count_vowel_strings(50), 316251); // The largest n
}
