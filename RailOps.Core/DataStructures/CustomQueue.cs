namespace RailOps.DataStructures;

// A queue is First In, First Out (FIFO): the first item added is the first one removed.
// This queue is built from linked nodes. It does not use the built-in Queue class.
public class CustomQueue<T>
{
    // One box in the chain: it holds a value and points to the next box.
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node? head;   // front of the queue (the next one to leave)
    private Node? tail;   // back of the queue (where new ones join)
    private int count;    // how many items are in the queue

    // How many items are waiting. Time: O(1)
    public int Count
    {
        get { return count; }
    }

    // True when nothing is waiting. Time: O(1)
    public bool IsEmpty
    {
        get { return count == 0; }
    }

    // Adds an item at the back. Time: O(1)
    public void Enqueue(T item)
    {
        Node newNode = new Node(item);

        if (tail == null)
        {
            // The queue was empty, so this node is both the front and the back.
            head = newNode;
            tail = newNode;
        }
        else
        {
            // Link the old last node to the new one, then the new one becomes the last.
            tail.Next = newNode;
            tail = newNode;
        }

        count++;
    }

    // Removes and returns the item at the front. Time: O(1)
    public T Dequeue()
    {
        if (head == null)
        {
            throw new InvalidOperationException("The queue is empty.");
        }

        T value = head.Value;
        head = head.Next;      // the second item becomes the front

        if (head == null)
        {
            tail = null;       // the queue is empty again
        }

        count--;
        return value;
    }

    // Returns the front item without removing it. Time: O(1)
    public T Peek()
    {
        if (head == null)
        {
            throw new InvalidOperationException("The queue is empty.");
        }

        return head.Value;
    }

    // Copies all items into an array, front first, so a page can show them. Time: O(n)
    public T[] ToArray()
    {
        T[] result = new T[count];
        Node? current = head;
        int index = 0;

        while (current != null)
        {
            result[index] = current.Value;
            current = current.Next;
            index++;
        }

        return result;
    }
}