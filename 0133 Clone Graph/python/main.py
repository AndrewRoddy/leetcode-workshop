def main():
    s = Solution()
    one, two = Node(1), Node(2)
    one.neighbors, two.neighbors = [two], [one]

    copy = s.cloneGraph(one)
    print(copy and f"{copy.val} is next to {copy.neighbors[0].val}")


class Node:
    """LeetCode's graph node"""
    def __init__(self, val=0, neighbors=None):
        self.val = val
        self.neighbors = neighbors if neighbors is not None else []


class Solution:
    def cloneGraph(self, node):
        """
        :type node: Optional[Node]
        :rtype: Optional[Node]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
