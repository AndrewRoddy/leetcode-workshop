struct Solution;

impl Solution {
    pub fn calc_equation(equations: Vec<Vec<String>>, values: Vec<f64>, queries: Vec<Vec<String>>) -> Vec<f64> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::calc_equation(vec![vec!["a".to_string(), "b".to_string()], vec!["b".to_string(), "c".to_string()]], vec![2.0, 3.0], vec![vec!["a".to_string(), "c".to_string()], vec!["b".to_string(), "a".to_string()], vec!["a".to_string(), "e".to_string()], vec!["a".to_string(), "a".to_string()], vec!["x".to_string(), "x".to_string()]]));
}

#[cfg(test)]
mod tests;
