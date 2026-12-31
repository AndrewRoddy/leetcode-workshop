import { TreeNode, makeTree, treeValues } from "./tree.ts";

export function insertIntoBST(root: TreeNode | null, val: number): TreeNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(treeValues(insertIntoBST(makeTree([4, 2, 7, 1, 3]), 5)));
}
