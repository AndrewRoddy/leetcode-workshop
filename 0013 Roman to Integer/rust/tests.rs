use crate::Solution;

/// Builds the numeral for a number, so every answer can be checked
fn to_roman(mut num: i32) -> String {
    let symbols = [
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ];
    let mut out = String::new();
    for (value, symbol) in symbols {
        while num >= value {
            out += symbol;
            num -= value;
        }
    }
    out
}

#[test]
fn examples() {
    assert_eq!(Solution::roman_to_int("III".to_string()), 3);
    assert_eq!(Solution::roman_to_int("V".to_string()), 5);
    assert_eq!(Solution::roman_to_int("LVIII".to_string()), 58);
    assert_eq!(Solution::roman_to_int("MCMXCIV".to_string()), 1994);
}

#[test]
fn every_numeral() {
    // 1 to 3999 is every input LeetCode allows
    for num in 1..=3999 {
        let numeral = to_roman(num);
        assert_eq!(Solution::roman_to_int(numeral.clone()), num, "{numeral}");
    }
}
