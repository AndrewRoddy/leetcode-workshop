struct Solution;

impl Solution {
    pub fn all_paths_source_target(graph: Vec<Vec<i32>>) -> Vec<Vec<i32>> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::all_paths_source_target(vec![vec![1, 2], vec![3], vec![3], vec![]]));
}

#[cfg(test)]
mod tests;
