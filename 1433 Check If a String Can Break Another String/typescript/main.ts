export function checkIfCanBreak(s1: string, s2: string): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(checkIfCanBreak("abc", "xya"));
}
