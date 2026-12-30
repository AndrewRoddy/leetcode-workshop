import { TreeNode, makeTree } from "./tree.ts";

export function findTarget(root: TreeNode | null, k: number): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(findTarget(makeTree([5, 3, 6, 2, 4, null, 7]), 9));
}
