import { TreeNode, makeTree } from "./tree.ts";

export function levelOrder(root: TreeNode | null): number[][] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(levelOrder(makeTree([3, 9, 20, null, null, 15, 7])));
}
