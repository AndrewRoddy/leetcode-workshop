export function findRedundantConnection(edges: number[][]): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(findRedundantConnection([[1, 2], [1, 3], [2, 3]]));
}
