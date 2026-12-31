export function validateStackSequences(pushed: number[], popped: number[]): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(validateStackSequences([1, 2, 3, 4, 5], [4, 5, 3, 2, 1]));
}
