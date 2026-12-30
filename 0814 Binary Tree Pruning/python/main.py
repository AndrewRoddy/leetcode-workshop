from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(tree_values(s.pruneTree(make_tree([1, None, 0, 0, 1]))))


class Solution:
    def pruneTree(self, root):
        """
        :type root: Optional[TreeNode]
        :rtype: Optional[TreeNode]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
