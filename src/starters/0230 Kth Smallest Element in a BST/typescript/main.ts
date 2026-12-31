import { TreeNode, makeTree } from "./tree.ts";

export function kthSmallest(root: TreeNode | null, k: number): number {
    // code here
    return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(kthSmallest(makeTree([3, 1, 4, null, 2]), 1));
}
