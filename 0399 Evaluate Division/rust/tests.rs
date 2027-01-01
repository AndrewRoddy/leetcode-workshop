use crate::Solution;

/// Decimals can be off by a tiny amount
fn is_close(a: Vec<f64>, b: Vec<f64>) -> bool {
    a.len() == b.len() && a.iter().zip(&b).all(|(x, y)| (x - y).abs() < 1e-5)
}

fn strings(items: &[&str]) -> Vec<String> {
    items.iter().map(|item| item.to_string()).collect()
}

#[test]
fn examples() {
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["b", "c"])], vec![2.0, 3.0], vec![strings(&["a", "c"]), strings(&["b", "a"]), strings(&["a", "e"]), strings(&["a", "a"]), strings(&["x", "x"])]), vec![6.0, 0.5, -1.0, 1.0, -1.0]));
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["b", "c"]), strings(&["bc", "cd"])], vec![1.5, 2.5, 5.0], vec![strings(&["a", "c"]), strings(&["c", "b"]), strings(&["bc", "cd"]), strings(&["cd", "bc"])]), vec![3.75, 0.4, 5.0, 0.2]));
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"])], vec![0.5], vec![strings(&["a", "b"]), strings(&["b", "a"]), strings(&["a", "c"]), strings(&["x", "y"])]), vec![0.5, 2.0, -1.0, -1.0]));
}

#[test]
fn edges() {
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["c", "d"])], vec![2.0, 4.0], vec![strings(&["a", "d"]), strings(&["d", "c"])]), vec![-1.0, 0.25])); // Two groups that never meet
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["c", "b"]), strings(&["c", "d"])], vec![2.0, 4.0, 8.0], vec![strings(&["a", "d"]), strings(&["d", "a"])]), vec![4.0, 0.25]));
}

#[test]
fn more_edges() {
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["b", "c"]), strings(&["c", "d"]), strings(&["d", "e"])], vec![2.0, 2.0, 2.0, 2.0], vec![strings(&["a", "e"]), strings(&["e", "a"]), strings(&["b", "d"])]), vec![16.0, 0.0625, 4.0])); // Four steps
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"])], vec![4.0], vec![strings(&["b", "b"]), strings(&["c", "c"])]), vec![1.0, -1.0])); // Only a known name divided by itself is 1
    assert!(is_close(Solution::calc_equation(vec![strings(&["a", "b"]), strings(&["a", "c"])], vec![2.0, 8.0], vec![strings(&["b", "c"]), strings(&["c", "b"])]), vec![4.0, 0.25])); // Has to go through a
}
