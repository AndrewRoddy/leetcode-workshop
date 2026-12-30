import { TreeNode, makeTree } from "./tree.ts";

export function findLeaves(root: TreeNode | null): number[][] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(findLeaves(makeTree([1, 2, 3, 4, 5])));
}
