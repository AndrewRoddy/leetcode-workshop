import { ListNode, listValues, makeList } from "./linked-list.ts";

export function splitListToParts(head: ListNode | null, k: number): (ListNode | null)[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(splitListToParts(makeList([1, 2, 3]), 5).map(listValues));
}
