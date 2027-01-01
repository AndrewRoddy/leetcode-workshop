use crate::Solution;

/// Decimals can be off by a tiny amount
fn is_close(a: f64, b: f64) -> bool {
    (a - b).abs() < 1e-5
}

#[test]
fn examples() {
    assert!(is_close(Solution::nth_person_gets_nth_seat(1), 1.0));
    assert!(is_close(Solution::nth_person_gets_nth_seat(2), 0.5));
}

#[test]
fn edges() {
    assert!(is_close(Solution::nth_person_gets_nth_seat(3), 0.5));
    assert!(is_close(Solution::nth_person_gets_nth_seat(100000), 0.5));
}

#[test]
fn more_edges() {
    assert!(is_close(Solution::nth_person_gets_nth_seat(10), 0.5));
    assert!(is_close(Solution::nth_person_gets_nth_seat(99999), 0.5));
}
