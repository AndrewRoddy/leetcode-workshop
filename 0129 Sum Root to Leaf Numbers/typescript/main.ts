import { TreeNode, makeTree } from "./tree.ts";

export function sumNumbers(root: TreeNode | null): number {
    // code here
    return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(sumNumbers(makeTree([1, 2, 3])));
}
