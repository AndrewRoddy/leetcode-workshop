export function calcEquation(equations: string[][], values: number[], queries: string[][]): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(calcEquation([["a", "b"], ["b", "c"]], [2, 3], [["a", "c"], ["b", "a"], ["a", "e"], ["a", "a"], ["x", "x"]]));
}
