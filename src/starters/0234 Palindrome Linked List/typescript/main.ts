import { ListNode, makeList } from "./linked-list.ts";

export function isPalindrome(head: ListNode | null): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(isPalindrome(makeList([1, 2, 2, 1])));
}
