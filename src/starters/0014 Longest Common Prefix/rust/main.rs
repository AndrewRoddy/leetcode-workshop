struct Solution;

impl Solution {
    pub fn longest_common_prefix(strs: Vec<String>) -> String {
        // code here
        String::new()
    }
}

fn main() {
    println!("{}", Solution::longest_common_prefix(vec!["flower".to_string(), "flow".to_string(), "flight".to_string()]));
}

#[cfg(test)]
mod tests;
