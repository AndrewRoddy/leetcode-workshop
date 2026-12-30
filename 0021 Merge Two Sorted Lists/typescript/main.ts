import { ListNode, listValues, makeList } from "./linked-list.ts";

export function mergeTwoLists(list1: ListNode | null, list2: ListNode | null): ListNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(listValues(mergeTwoLists(makeList([1, 2, 4]), makeList([1, 3, 4]))));
}
