namespace Week8;

public class DataContainer<T> where T : DataItem
{
    private readonly List<T> _items = new();

    public void AddItem(T item)
    {
        _items.Add(item);
    }

    public long GetTotalSize()
    {
        long total = new();
        foreach(T items in _items)
        {
            total += items.GetSize();
        }

        return total;
    }
}