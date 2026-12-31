import { TreeNode, makeTree, treeValues } from "./tree.ts";

export function removeLeafNodes(root: TreeNode | null, target: number): TreeNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(treeValues(removeLeafNodes(makeTree([1, 2, 3, 2, null, 2, 4]), 2)));
}
