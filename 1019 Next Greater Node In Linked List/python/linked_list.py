class ListNode:
    """LeetCode's linked list node"""
    def __init__(self, val=0, next=None):
        self.val = val
        self.next = next


def make_list(values):
    head = None
    for value in reversed(values):
        head = ListNode(value, head)
    return head


def list_values(head):
    values = []
    while head:
        values.append(head.val)
        head = head.next
    return values
