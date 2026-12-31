def main():
    s = Solution()
    print(s.maxDepth(Node(1, [Node(3, [Node(5), Node(6)]), Node(2), Node(4)])))


class Node:
    """LeetCode's n-ary tree node"""
    def __init__(self, val=None, children=None):
        self.val = val
        self.children = children or []


class Solution:
    def maxDepth(self, root):
        """
        :type root: Optional[Node]
        :rtype: int
        """
        # code here
        return 0


if __name__ == "__main__":
    main()
