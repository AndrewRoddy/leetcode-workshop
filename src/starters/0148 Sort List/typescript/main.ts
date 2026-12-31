import { ListNode, listValues, makeList } from "./linked-list.ts";

export function sortList(head: ListNode | null): ListNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(listValues(sortList(makeList([4, 2, 1, 3]))));
}
