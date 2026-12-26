namespace RailOps.DataStructures;

// A stack is Last In, First Out (LIFO): the last item added is the first one removed.
// This stack is built on an array that grows when it gets full.
// It does not use the built-in Stack class.
public class CustomStack<T>
{
    private T[] items;    // the array that holds the items
    private int count;    // how many items are in the stack (also the next free slot)

    public CustomStack()
    {
        items = new T[4];   // start with room for 4 items
        count = 0;
    }

    // How many items are in the stack. Time: O(1)
    public int Count
    {
        get { return count; }
    }

    // True when the stack has no items. Time: O(1)
    public bool IsEmpty
    {
        get { return count == 0; }
    }

    // Puts an item on top. Time: O(1) on average
    // (when the array is full it is copied once into a bigger one, which is O(n))
    public void Push(T item)
    {
        if (count == items.Length)
        {
            Grow();
        }

        items[count] = item;
        count++;
    }

    // Makes a new array twice as big and copies the old items into it.
    private void Grow()
    {
        T[] bigger = new T[items.Length * 2];

        for (int i = 0; i < count; i++)
        {
            bigger[i] = items[i];
        }

        items = bigger;
    }

    // Removes and returns the item on top. Time: O(1)
    public T Pop()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("The stack is empty.");
        }

        count--;
        T value = items[count];
        items[count] = default!;   // clear the slot so it is not kept by mistake
        return value;
    }

    // Returns the item on top without removing it. Time: O(1)
    public T Peek()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("The stack is empty.");
        }

        return items[count - 1];
    }

    // Copies all items into a new array, top item first, so a page can show them. Time: O(n)
    public T[] ToArray()
    {
        T[] result = new T[count];

        for (int i = 0; i < count; i++)
        {
            result[i] = items[count - 1 - i];
        }

        return result;
    }
}