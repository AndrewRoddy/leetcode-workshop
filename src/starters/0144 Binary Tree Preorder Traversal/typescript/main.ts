import { TreeNode, makeTree } from "./tree.ts";

export function preorderTraversal(root: TreeNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(preorderTraversal(makeTree([1, null, 2, 3])));
}
