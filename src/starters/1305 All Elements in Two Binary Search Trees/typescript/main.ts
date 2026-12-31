import { TreeNode, makeTree } from "./tree.ts";

export function getAllElements(root1: TreeNode | null, root2: TreeNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(getAllElements(makeTree([2, 1, 4]), makeTree([1, 0, 3])));
}
