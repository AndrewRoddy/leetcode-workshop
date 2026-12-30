from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(tree_values(s.convertBST(make_tree([4, 1, 6, 0, 2, 5, 7, None, None, None, 3, None, None, None, 8]))))


class Solution:
    def convertBST(self, root):
        """
        :type root: Optional[TreeNode]
        :rtype: Optional[TreeNode]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
