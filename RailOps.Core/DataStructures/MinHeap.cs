
using RailOps.Models;

namespace RailOps.DataStructures;

public class MinHeap
{
    private Incident[] items;
    private int count;

    // Constructor
    public MinHeap()
    {
        items = new Incident[10];
        count = 0;
    }

    // Number of incidents
    public int Count
    {
        get { return count; }
    }

    // Check whether heap is empty
    public bool IsEmpty
    {
        get { return count == 0; }
    }

    // Compare incidents by severity, then ID
    private int Compare(Incident first, Incident second)
    {
        if (first.Severity < second.Severity)
            return -1;

        if (first.Severity > second.Severity)
            return 1;

        if (first.Id < second.Id)
            return -1;

        if (first.Id > second.Id)
            return 1;

        return 0;
    }

    // Resize array when full
    private void Resize()
    {
        Incident[] newItems = new Incident[items.Length * 2];

        for (int i = 0; i < count; i++)
        {
            newItems[i] = items[i];
        }

        items = newItems;
    }

    // Insert incident: O(log n) amortized
    public void Insert(Incident incident)
    {
        if (incident == null)
        {
            throw new ArgumentNullException(nameof(incident));
        }

        if (count == items.Length)
        {
            Resize();
        }

        int index = count;
        items[index] = incident;
        count++;

        // Move upwards
        while (index > 0)
        {
            int parent = (index - 1) / 2;

            if (Compare(items[index], items[parent]) < 0)
            {
                Incident temp = items[index];
                items[index] = items[parent];
                items[parent] = temp;

                index = parent;
            }
            else
            {
                break;
            }
        }
    }

    // Return highest-priority incident: O(1)
    public Incident? PeekMin()
    {
        if (IsEmpty)
        {
            return null;
        }

        return items[0];
    }

    // Remove highest-priority incident: O(log n)
    public Incident? ExtractMin()
    {
        if (IsEmpty)
        {
            return null;
        }

        Incident minimum = items[0];

        count--;

        if (count > 0)
        {
            items[0] = items[count];
            items[count] = null!;

            SiftDown(0);
        }
        else
        {
            items[0] = null!;
        }

        return minimum;
    }

    // Restore heap property downwards
    private void SiftDown(int index)
    {
        while (true)
        {
            int left = (2 * index) + 1;
            int right = (2 * index) + 2;

            int smallest = index;

            if (left < count &&
                Compare(items[left], items[smallest]) < 0)
            {
                smallest = left;
            }

            if (right < count &&
                Compare(items[right], items[smallest]) < 0)
            {
                smallest = right;
            }

            if (smallest == index)
            {
                break;
            }

            Incident temp = items[index];
            items[index] = items[smallest];
            items[smallest] = temp;

            index = smallest;
        }
    }

    // Return a copy of heap array: O(n)
    public Incident[] ToArray()
    {
        Incident[] result = new Incident[count];

        for (int i = 0; i < count; i++)
        {
            result[i] = items[i];
        }

        return result;
    }
}
