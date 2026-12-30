import { TreeNode, makeTree } from "./tree.ts";

export function largestValues(root: TreeNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(largestValues(makeTree([1, 3, 2, 5, 3, null, 9])));
}
