use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::reverse(123), 321);
    assert_eq!(Solution::reverse(-123), -321);
    assert_eq!(Solution::reverse(120), 21);
}

#[test]
fn edges() {
    assert_eq!(Solution::reverse(0), 0);
    assert_eq!(Solution::reverse(-2147483412), -2143847412);
}

#[test]
fn too_big() {
    // Doesn't fit in 32 bits once reversed
    assert_eq!(Solution::reverse(1534236469), 0);
    assert_eq!(Solution::reverse(i32::MAX), 0);
    assert_eq!(Solution::reverse(i32::MIN), 0);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::reverse(-10), -1);
    assert_eq!(Solution::reverse(1000000003), 0); // 3000000001 is too big
    assert_eq!(Solution::reverse(1463847412), 2147483641); // Just fits
    assert_eq!(Solution::reverse(-1463847412), -2147483641);
    assert_eq!(Solution::reverse(-1563847412), 0);
    assert_eq!(Solution::reverse(900000), 9);
}
