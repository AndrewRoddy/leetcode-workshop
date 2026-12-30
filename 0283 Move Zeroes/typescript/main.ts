export function moveZeroes(nums: number[]): void {
    // code here
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const nums = [0, 1, 0, 3, 12];
    moveZeroes(nums);
    console.log(nums);
}
