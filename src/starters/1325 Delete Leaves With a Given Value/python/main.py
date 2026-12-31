from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(tree_values(s.removeLeafNodes(make_tree([1, 2, 3, 2, None, 2, 4]), 2)))


class Solution:
    def removeLeafNodes(self, root, target):
        """
        :type root: Optional[TreeNode]
        :type target: int
        :rtype: Optional[TreeNode]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
