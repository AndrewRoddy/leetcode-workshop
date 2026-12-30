from linked_list import ListNode, list_values, make_list


def main():
    s = Solution()
    print([list_values(part) for part in s.splitListToParts(make_list([1, 2, 3]), 5)])


class Solution:
    def splitListToParts(self, head, k):
        """
        :type head: Optional[ListNode]
        :type k: int
        :rtype: List[Optional[ListNode]]
        """
        # code here
        return []


if __name__ == "__main__":
    main()
