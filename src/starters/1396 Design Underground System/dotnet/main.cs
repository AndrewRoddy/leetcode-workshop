public class UndergroundSystem
{
    public UndergroundSystem()
    {
        // code here
    }

    public void CheckIn(int id, string stationName, int t)
    {
        // code here
    }

    public void CheckOut(int id, string stationName, int t)
    {
        // code here
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        // code here
        return 0;
    }
}

public class Program
{
    public static void Main()
    {
        var system = new UndergroundSystem();
        system.CheckIn(45, "Leyton", 3);
        system.CheckIn(32, "Paradise", 8);
        system.CheckOut(45, "Waterloo", 15);
        system.CheckOut(32, "Cambridge", 22);
        Console.WriteLine(system.GetAverageTime("Paradise", "Cambridge"));
        system.CheckIn(10, "Leyton", 24);
        system.CheckOut(10, "Waterloo", 38);
        Console.WriteLine(system.GetAverageTime("Leyton", "Waterloo"));
    }
}
