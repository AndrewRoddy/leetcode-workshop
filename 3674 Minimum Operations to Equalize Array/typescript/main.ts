export function minOperations(nums: number[]): number {
  let total: number = 0;
  let first: number = nums[0];
  for (let num of nums) {
    if (num !== first) {
      total += 1;
    }
  }
  return total;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
  console.log(minOperations([1, 2]));
}
