import { TreeNode, makeTree } from "./tree.ts";

export function leafSimilar(root1: TreeNode | null, root2: TreeNode | null): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(leafSimilar(makeTree([3, 5, 1, 6, 2, 9, 8, null, null, 7, 4]), makeTree([3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8])));
}
