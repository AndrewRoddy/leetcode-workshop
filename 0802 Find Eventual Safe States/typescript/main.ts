export function eventualSafeNodes(graph: number[][]): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(eventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []]));
}
