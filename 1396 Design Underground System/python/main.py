def main():
    system = UndergroundSystem()
    system.checkIn(45, "Leyton", 3)
    system.checkIn(32, "Paradise", 8)
    system.checkOut(45, "Waterloo", 15)
    system.checkOut(32, "Cambridge", 22)
    print(system.getAverageTime("Paradise", "Cambridge"))
    system.checkIn(10, "Leyton", 24)
    system.checkOut(10, "Waterloo", 38)
    print(system.getAverageTime("Leyton", "Waterloo"))


class UndergroundSystem:
    def __init__(self):
        # code here
        pass

    def checkIn(self, id, stationName, t):
        """
        :type id: int
        :type stationName: str
        :type t: int
        :rtype: None
        """
        # code here
        pass

    def checkOut(self, id, stationName, t):
        """
        :type id: int
        :type stationName: str
        :type t: int
        :rtype: None
        """
        # code here
        pass

    def getAverageTime(self, startStation, endStation):
        """
        :type startStation: str
        :type endStation: str
        :rtype: float
        """
        # code here
        return 0.0


if __name__ == "__main__":
    main()
