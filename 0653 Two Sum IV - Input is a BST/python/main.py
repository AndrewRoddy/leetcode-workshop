from tree import TreeNode, make_tree, tree_values


def main():
    s = Solution()
    print(s.findTarget(make_tree([5, 3, 6, 2, 4, None, 7]), 9))


class Solution:
    def findTarget(self, root, k):
        """
        :type root: Optional[TreeNode]
        :type k: int
        :rtype: bool
        """
        # code here
        return False


if __name__ == "__main__":
    main()
