import { ListNode, makeList } from "./linked-list.ts";

export function nextLargerNodes(head: ListNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(nextLargerNodes(makeList([2, 1, 5])));
}
