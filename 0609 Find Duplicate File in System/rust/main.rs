struct Solution;

impl Solution {
    pub fn find_duplicate(paths: Vec<String>) -> Vec<Vec<String>> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::find_duplicate(vec!["root/a 1.txt(abcd) 2.txt(efgh)".to_string(), "root/c 3.txt(abcd)".to_string(), "root/c/d 4.txt(efgh)".to_string(), "root 4.txt(efgh)".to_string()]));
}

#[cfg(test)]
mod tests;
