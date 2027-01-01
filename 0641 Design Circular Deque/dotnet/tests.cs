using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var deque = new MyCircularDeque(3);
        Assert.True(deque.InsertLast(1));
        Assert.True(deque.InsertLast(2));
        Assert.True(deque.InsertFront(3));
        Assert.False(deque.InsertFront(4));
        Assert.Equal(2, deque.GetRear());
        Assert.True(deque.IsFull());
        Assert.True(deque.DeleteLast());
        Assert.True(deque.InsertFront(4));
        Assert.Equal(4, deque.GetFront());
    }

    [Fact]
    public void Empty()
    {
        var deque = new MyCircularDeque(2);
        Assert.True(deque.IsEmpty());
        Assert.False(deque.IsFull());
        Assert.Equal(-1, deque.GetFront());
        Assert.Equal(-1, deque.GetRear());
        Assert.False(deque.DeleteFront());
        Assert.False(deque.DeleteLast());
    }

    [Fact]
    public void WrapsAround()
    {
        var deque = new MyCircularDeque(2);
        Assert.True(deque.InsertLast(1));
        Assert.True(deque.InsertLast(2));
        Assert.True(deque.DeleteFront());
        Assert.True(deque.InsertLast(3));
        Assert.Equal(2, deque.GetFront());
        Assert.Equal(3, deque.GetRear());
        Assert.False(deque.InsertLast(4));
        Assert.True(deque.DeleteFront());
        Assert.True(deque.DeleteFront());
        Assert.True(deque.IsEmpty());
    }

    [Fact]
    public void RoomForOne()
    {
        var deque = new MyCircularDeque(1);
        Assert.True(deque.InsertFront(0));
        Assert.Equal(0, deque.GetFront());
        Assert.Equal(0, deque.GetRear()); // The same one
        Assert.True(deque.IsFull());
        Assert.False(deque.InsertLast(4));
        Assert.True(deque.DeleteLast());
        Assert.True(deque.InsertLast(7));
        Assert.Equal(7, deque.GetFront());
    }

    [Fact]
    public void FrontWrapsAround()
    {
        var deque = new MyCircularDeque(3);
        Assert.True(deque.InsertFront(1));
        Assert.True(deque.InsertFront(2));
        Assert.True(deque.InsertLast(3));
        Assert.Equal(2, deque.GetFront());
        Assert.Equal(3, deque.GetRear());
        Assert.True(deque.DeleteFront());
        Assert.Equal(1, deque.GetFront());
        Assert.True(deque.DeleteLast());
        Assert.Equal(1, deque.GetRear());
        Assert.True(deque.InsertFront(4));
        Assert.True(deque.InsertFront(5));
        Assert.True(deque.IsFull());
        Assert.Equal(5, deque.GetFront());
        Assert.Equal(1, deque.GetRear());
    }

    [Fact]
    public void Biggest()
    {
        // Room for 1000, the most LeetCode allows. Then the first 300 move to the back
        var deque = new MyCircularDeque(1000);
        for (int i = 0; i < 1000; i++) Assert.True(deque.InsertLast(i));
        Assert.True(deque.IsFull());
        for (int i = 0; i < 300; i++)
        {
            Assert.Equal(i, deque.GetFront());
            Assert.True(deque.DeleteFront());
            Assert.True(deque.InsertLast(i));
        }
        Assert.Equal(300, deque.GetFront());
        Assert.Equal(299, deque.GetRear());
    }
}
