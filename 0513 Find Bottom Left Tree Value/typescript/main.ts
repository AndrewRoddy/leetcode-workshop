import { TreeNode, makeTree } from "./tree.ts";

export function findBottomLeftValue(root: TreeNode | null): number {
    // code here
    return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(findBottomLeftValue(makeTree([2, 1, 3])));
}
