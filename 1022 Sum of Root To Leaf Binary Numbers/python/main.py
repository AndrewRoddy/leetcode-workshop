from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(s.sumRootToLeaf(make_tree([1, 0, 1, 0, 1, 0, 1])))


class Solution:
    def sumRootToLeaf(self, root):
        """
        :type root: Optional[TreeNode]
        :rtype: int
        """
        # code here
        return 0


if __name__ == "__main__":
    main()
