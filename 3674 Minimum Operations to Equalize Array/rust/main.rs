struct Solution;

impl Solution {
    pub fn min_operations(nums: Vec<i32>) -> i32 {
        for i in 1..nums.len() {
            if nums[i - 1] != nums[i] {
                return 1;
            }
        }
        return 0;
    }
}

fn main() {
    println!("{}", Solution::min_operations(vec![1, 2]));
    println!("{}", Solution::min_operations(vec![5, 5, 5]));
    println!("{}", Solution::min_operations(vec![1, 2, 3]));
}

#[cfg(test)]
mod tests;
