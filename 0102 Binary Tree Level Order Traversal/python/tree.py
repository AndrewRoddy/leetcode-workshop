from collections import deque


class TreeNode:
    """LeetCode's tree node"""
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def make_tree(values):
    """Builds a tree from LeetCode's format, like [4, 2, 7, None, 3]"""
    if not values:
        return None
    nodes = [None if value is None else TreeNode(value) for value in values]
    children = deque(nodes[1:])
    for node in nodes:
        if node:
            node.left = children.popleft() if children else None
            node.right = children.popleft() if children else None
    return nodes[0]


def tree_values(root):
    """Turns a tree back into LeetCode's format"""
    values = []
    nodes = deque([root])
    while nodes:
        node = nodes.popleft()
        values.append(node.val if node else None)
        if node:
            nodes += [node.left, node.right]
    while values and values[-1] is None:
        values.pop()
    return values
