from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(s.isSameTree(make_tree([1, 2, 3]), make_tree([1, 2, 3])))


class Solution:
    def isSameTree(self, p, q):
        """
        :type p: Optional[TreeNode]
        :type q: Optional[TreeNode]
        :rtype: bool
        """
        # code here
        return False


if __name__ == "__main__":
    main()
