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
}
