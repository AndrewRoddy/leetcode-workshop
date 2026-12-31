import { TreeNode, makeTree } from "./tree.ts";

export function sumRootToLeaf(root: TreeNode | null): number {
    // code here
    return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(sumRootToLeaf(makeTree([1, 0, 1, 0, 1, 0, 1])));
}
