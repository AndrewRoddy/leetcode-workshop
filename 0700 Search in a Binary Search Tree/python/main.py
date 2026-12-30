from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(tree_values(s.searchBST(make_tree([4, 2, 7, 1, 3]), 2)))


class Solution:
    def searchBST(self, root, val):
        """
        :type root: Optional[TreeNode]
        :type val: int
        :rtype: Optional[TreeNode]
        """
        # code here
        return None


if __name__ == "__main__":
    main()
