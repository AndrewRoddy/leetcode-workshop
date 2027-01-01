using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var system = new UndergroundSystem();
        system.CheckIn(45, "Leyton", 3);
        system.CheckIn(32, "Paradise", 8);
        system.CheckOut(45, "Waterloo", 15);
        system.CheckOut(32, "Cambridge", 22);
        Assert.Equal(14.0, system.GetAverageTime("Paradise", "Cambridge"), 5);
        system.CheckIn(10, "Leyton", 24);
        system.CheckOut(10, "Waterloo", 38);
        Assert.Equal(13.0, system.GetAverageTime("Leyton", "Waterloo"), 5);
    }

    [Fact]
    public void Decimals()
    {
        var system = new UndergroundSystem();
        system.CheckIn(1, "A", 1);
        system.CheckOut(1, "B", 4);
        system.CheckIn(1, "A", 5);
        system.CheckOut(1, "B", 9);
        Assert.Equal(3.5, system.GetAverageTime("A", "B"), 5);
        system.CheckIn(2, "A", 10);
        system.CheckOut(2, "B", 13);
        Assert.Equal(3.3333333333333335, system.GetAverageTime("A", "B"), 5);
    }

    [Fact]
    public void BothDirections()
    {
        var system = new UndergroundSystem();
        system.CheckIn(1, "A", 1);
        system.CheckOut(1, "B", 11);
        system.CheckIn(1, "B", 20);
        system.CheckOut(1, "A", 40);
        Assert.Equal(10.0, system.GetAverageTime("A", "B"), 5);
        Assert.Equal(20.0, system.GetAverageTime("B", "A"), 5);
    }

    [Fact]
    public void SimilarNames()
    {
        // Both pairs look the same when joined together
        var system = new UndergroundSystem();
        system.CheckIn(1, "ab", 1);
        system.CheckIn(2, "a", 1);
        system.CheckOut(1, "c", 11);
        system.CheckOut(2, "bc", 21);
        Assert.Equal(10.0, system.GetAverageTime("ab", "c"), 5);
        Assert.Equal(20.0, system.GetAverageTime("a", "bc"), 5);
    }

    [Fact]
    public void ManyPeople()
    {
        // 5000 people who are all inside at the same time. Trips take 10001 to 15000
        var system = new UndergroundSystem();
        for (int i = 1; i <= 5000; i++) system.CheckIn(i, "A", i);
        for (int i = 1; i <= 5000; i++) system.CheckOut(i, "B", 10000 + 2 * i);
        Assert.Equal(12500.5, system.GetAverageTime("A", "B"), 5);
    }
}
