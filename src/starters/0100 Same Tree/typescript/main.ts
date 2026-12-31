import { TreeNode, makeTree } from "./tree.ts";

export function isSameTree(p: TreeNode | null, q: TreeNode | null): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(isSameTree(makeTree([1, 2, 3]), makeTree([1, 2, 3])));
}
