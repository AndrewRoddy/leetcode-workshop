// LeetCode's linked list node
export class ListNode {
    val: number;
    next: ListNode | null;
    constructor(val?: number, next?: ListNode | null) {
        this.val = val ?? 0;
        this.next = next ?? null;
    }
}

export function makeList(values: number[]): ListNode | null {
    return values.reduceRight<ListNode | null>((next, value) => new ListNode(value, next), null);
}

export function listValues(head: ListNode | null): number[] {
    const values: number[] = [];
    for (; head !== null; head = head.next) values.push(head.val);
    return values;
}
