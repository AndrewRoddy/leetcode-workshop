export function minOperations(nums: number[]): number {
  for (let i: number = 1; i < nums.length; ++i) {
    if (nums[i - 1] != nums[i]) {
      return 1;
    }
  }
  return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
  console.log(minOperations([1, 2]));
  console.log(minOperations([5, 5, 5]));
  console.log(minOperations([1, 2, 3]));
}
