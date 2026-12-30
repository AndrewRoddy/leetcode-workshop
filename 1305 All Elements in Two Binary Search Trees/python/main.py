from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(s.getAllElements(make_tree([2, 1, 4]), make_tree([1, 0, 3])))


class Solution:
    def getAllElements(self, root1, root2):
        """
        :type root1: Optional[TreeNode]
        :type root2: Optional[TreeNode]
        :rtype: List[int]
        """
        # code here
        return []


if __name__ == "__main__":
    main()
