from tree import TreeNode, make_tree


def main():
    s = Solution()
    root = make_tree([3, 5, 1, 6, 2, 0, 8, None, None, 7, 4])
    print(s.distanceK(root, root.left, 2))


class Solution:
    def distanceK(self, root, target, k):
        """
        :type root: TreeNode
        :type target: TreeNode
        :type k: int
        :rtype: List[int]
        """
        # code here
        return []


if __name__ == "__main__":
    main()
