def main():
    map = MyHashMap()
    map.put(1, 1)
    map.put(2, 2)
    print(map.get(1))
    print(map.get(3))
    map.put(2, 1)
    print(map.get(2))
    map.remove(2)
    print(map.get(2))


class MyHashMap:
    def __init__(self):
        # code here
        pass

    def put(self, key, value):
        """
        :type key: int
        :type value: int
        :rtype: None
        """
        # code here
        pass

    def get(self, key):
        """
        :type key: int
        :rtype: int
        """
        # code here
        return 0

    def remove(self, key):
        """
        :type key: int
        :rtype: None
        """
        # code here
        pass


if __name__ == "__main__":
    main()
