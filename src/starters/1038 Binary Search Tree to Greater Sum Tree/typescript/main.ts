import { TreeNode, makeTree, treeValues } from "./tree.ts";

export function bstToGst(root: TreeNode | null): TreeNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(treeValues(bstToGst(makeTree([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8]))));
}
