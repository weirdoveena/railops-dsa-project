using RailOps.Models;

namespace RailOps.DataStructures;

// Custom Hash Table using Separate Chaining.
public class CustomHashTable
{
    private class Node
    {
        public Train Value;
        public Node? Next;

        public Node(Train value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node?[] buckets = new Node?[8];
    private int count = 0;

    public int Count
    {
        get { return count; }
    }

    // Converts a train ID into a bucket index.
    // Time: O(k), where k is the length of the ID.
    private int Hash(string id)
    {
        uint hash = 0;

        foreach (char ch in id)
        {
            hash = unchecked(hash * 31 + ch);
        }

        return (int)(hash % (uint)buckets.Length);
    }

    // Adds a train if its ID does not already exist.
    // Average Time: O(1) for bounded-length IDs.
    public bool Add(Train train)
    {
        if (Contains(train.Id))
        {
            return false;
        }

        if ((count + 1) * 4 > buckets.Length * 3)
        {
            Resize();
        }

        int index = Hash(train.Id);

        Node newNode = new Node(train);
        newNode.Next = buckets[index];
        buckets[index] = newNode;

        count++;
        return true;
    }

    // Finds a train using its ID.
    // Average Time: O(1) for bounded-length IDs.
    public Train? Find(string id)
    {
        int index = Hash(id);
        Node? current = buckets[index];

        while (current != null)
        {
            if (current.Value.Id == id)
            {
                return current.Value;
            }

            current = current.Next;
        }

        return null;
    }

    // Checks whether a train exists.
    // Average Time: O(1) for bounded-length IDs.
    public bool Contains(string id)
    {
        return Find(id) != null;
    }

    // Removes a train using its ID.
    // Average Time: O(1) for bounded-length IDs.
    public bool Remove(string id)
    {
        int index = Hash(id);

        Node? current = buckets[index];
        Node? previous = null;

        while (current != null)
        {
            if (current.Value.Id == id)
            {
                if (previous == null)
                {
                    buckets[index] = current.Next;
                }
                else
                {
                    previous.Next = current.Next;
                }

                count--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;
    }

    // Returns all trains in an array.
    // Time: O(n + b), where b is the number of buckets.
    public Train[] GetAll()
    {
        Train[] result = new Train[count];
        int index = 0;

        for (int i = 0; i < buckets.Length; i++)
        {
            Node? current = buckets[i];

            while (current != null)
            {
                result[index] = current.Value;
                index++;

                current = current.Next;
            }
        }

        return result;
    }

    // Doubles the table size and rehashes all trains.
    // Expected Time: O(n + b) for bounded-length IDs.
    private void Resize()
    {
        Node?[] oldBuckets = buckets;

        buckets = new Node?[oldBuckets.Length * 2];
        count = 0;

        for (int i = 0; i < oldBuckets.Length; i++)
        {
            Node? current = oldBuckets[i];

            while (current != null)
            {
                Add(current.Value);
                current = current.Next;
            }
        }
    }
}