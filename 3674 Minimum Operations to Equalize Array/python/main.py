def main():
    s = Solution()
    print(s.minOperations([1, 2]))
    print(s.minOperations([5, 5, 5]))
    print(s.minOperations([1, 2, 3]))


class Solution:
    def minOperations(self, nums):
        """
        :type nums: List[int]
        :rtype: int
        """
        for i in range(1, len(nums)):
            if nums[i - 1] != nums[i]:
                return 1
        return 0


if __name__ == "__main__":
    main()
