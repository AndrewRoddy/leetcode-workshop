use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::int_to_roman(3749), "MMMDCCXLIX");
    assert_eq!(Solution::int_to_roman(58), "LVIII");
    assert_eq!(Solution::int_to_roman(1994), "MCMXCIV");
}

#[test]
fn edges() {
    assert_eq!(Solution::int_to_roman(1), "I");
    assert_eq!(Solution::int_to_roman(4), "IV");
    assert_eq!(Solution::int_to_roman(10), "X");
    assert_eq!(Solution::int_to_roman(444), "CDXLIV");
    assert_eq!(Solution::int_to_roman(3000), "MMM");
    assert_eq!(Solution::int_to_roman(3888), "MMMDCCCLXXXVIII"); // The longest one
    assert_eq!(Solution::int_to_roman(3999), "MMMCMXCIX");
}

#[test]
fn more_edges() {
    assert_eq!(Solution::int_to_roman(9), "IX");
    assert_eq!(Solution::int_to_roman(40), "XL");
    assert_eq!(Solution::int_to_roman(90), "XC");
    assert_eq!(Solution::int_to_roman(400), "CD");
    assert_eq!(Solution::int_to_roman(900), "CM");
    assert_eq!(Solution::int_to_roman(500), "D");
    assert_eq!(Solution::int_to_roman(2025), "MMXXV");
    assert_eq!(Solution::int_to_roman(1666), "MDCLXVI"); // One of each
}
