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

#[test]
fn more_edges() {
    assert_eq!(Solution::count_vowel_strings(4), 70);
    assert_eq!(Solution::count_vowel_strings(10), 1001);
    assert_eq!(Solution::count_vowel_strings(49), 292825);
}
