import { TreeNode, makeTree } from "./tree.ts";

export function inorderTraversal(root: TreeNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(inorderTraversal(makeTree([1, null, 2, 3])));
}
