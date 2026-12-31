def main():
    s = Solution()
    print(s.minOperations([1, 2]))


class Solution:
    def minOperations(self, nums):
        """
        :type nums: List[int]
        :rtype: int
        """
        first = nums[0]
        total = 0
        for num in nums:
            if num != first:
                total += 1

        # code here
        return total


if __name__ == "__main__":
    main()
