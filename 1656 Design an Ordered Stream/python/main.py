def main():
    stream = OrderedStream(5)
    print(stream.insert(3, "ccccc"))
    print(stream.insert(1, "aaaaa"))
    print(stream.insert(2, "bbbbb"))
    print(stream.insert(5, "eeeee"))
    print(stream.insert(4, "ddddd"))


class OrderedStream:
    def __init__(self, n):
        """
        :type n: int
        """
        # code here
        pass

    def insert(self, idKey, value):
        """
        :type idKey: int
        :type value: str
        :rtype: List[str]
        """
        # code here
        return []


if __name__ == "__main__":
    main()
