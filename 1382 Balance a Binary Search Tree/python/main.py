from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(tree_values(s.balanceBST(make_tree([1, None, 2, None, 3, None, 4]))))


class Solution:
    def balanceBST(self, root):
        """
        :type root: Optional[TreeNode]
        :rtype: Optional[TreeNode]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
