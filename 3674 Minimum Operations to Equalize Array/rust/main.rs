struct Solution;

impl Solution {
    pub fn min_operations(nums: Vec<i32>) -> i32 {
        let mut total = 0;
        let first = nums[0].clone();
        for num in nums {
            if num != first {
                total += 1;
            }
        }
        return total;
    }
}

fn main() {
    println!("{}", Solution::min_operations(vec![1, 2]));
}

#[cfg(test)]
mod tests;
