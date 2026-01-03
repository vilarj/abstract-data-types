namespace ADT.Bag;

/**
 * Class for a non-homogeneous bag.
 */
public class Bag : IBag
{
    private const int DEFAULT_SIZE = 10;
    private int count;
    private object[] items;

    public Bag()
    {
        items = new object[DEFAULT_SIZE];
        count = 0;
    }

    public Bag(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        items = new object[size];
        count = 0;
    }

    public int Count() => count;
    
    public bool IsEmpty() => count == 0;

    public int CountItem(object item)
    {
        if (count == 0) return 0;
        
        var numberOfOccurrences = 0;
        
        for (var i = 0; i < count; i++)
        {
            if (Equals(items[i], item)) numberOfOccurrences++;
        }
        
        return numberOfOccurrences;
    }
    
    public void AddItem(object item)
    {
        if (count == items.Length) ResizeBag();
        
        items[count++] = item;
    }

    public void RemoveItem()
    {
        Random random = new();
        var randomIndex = random.Next(count);
        items[randomIndex] = items[--count];
    }

    public void RemoveItem(object item)
    {
        if (count == 0) return;
        
        for (var i = 0; i < count; i++)
        {
            if (items[i].Equals(item)) items[i] = items[--count];
        }
    }

    public void Clear()
    {
        Array.Clear(items, 0, count);
        count = 0;
    }

    public void ShowBag()
    {
        Console.Write("[");

        for (var i = 0; i < count; i++)
        {
            Console.Write(items[i]);

            if (i < count - 1)
                Console.Write(", ");
        }

        Console.WriteLine("]");
    }

    private void ResizeBag()
    {
        var newSize = items.Length == 0 ? DEFAULT_SIZE : items.Length * 2;
        var newItems = new object[newSize];
        Array.Copy(items, newItems, count);
        items = newItems;
    }
}