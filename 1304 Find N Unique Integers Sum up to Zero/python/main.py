def main():
    s = Solution()
    print(s.sumZero(5))


class Solution:
    def sumZero(self, n):
        """
        :type n: int
        :rtype: List[int]
        """
        arr = []
        for i in range(n):
            print(f"{n}")
            if round(n / 2) <= i:
                print("half")
        return []


if __name__ == "__main__":
    main()
