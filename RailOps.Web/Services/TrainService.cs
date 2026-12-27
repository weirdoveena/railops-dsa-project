using RailOps.Models;
using RailOps.DataStructures;

namespace RailOps.Services;

public class TrainService
{
    private readonly CustomHashTable trains = new CustomHashTable();
    private readonly UndoService undo;
    private readonly NotificationService notifications;
    private readonly object padlock = new object();

    public TrainService(UndoService undo, NotificationService notifications)
    {
        this.undo = undo;
        this.notifications = notifications;
    }

    // Adds a new train.
    // Average time: O(1) amortized for bounded-length IDs.
    public bool Add(Train train)
    {
        lock (padlock)
        {
            return trains.Add(train);
        }
    }

    // Removes a train using its ID.
    public bool Remove(string id)
    {
        lock (padlock)
        {
            return trains.Remove(id);
        }
    }

    // Finds a train using its ID.
    public Train? Find(string id)
    {
        lock (padlock)
        {
            return trains.Find(id);
        }
    }

    // Checks whether a train exists.
    public bool Contains(string id)
    {
        lock (padlock)
        {
            return trains.Contains(id);
        }
    }

    // Returns all trains.
    // Time: O(n + b), where b is the number of buckets.
    public Train[] GetAll()
    {
        lock (padlock)
        {
            return trains.GetAll();
        }
    }

    // Sorts trains by delay using Merge Sort.
    public Train[] GetSortedByDelay()
    {
        lock (padlock)
        {
            return MergeSort.ByDelay(trains.GetAll());
        }
    }

    // Sorts trains by departure time using Merge Sort.
    public Train[] GetSortedByDeparture()
    {
        lock (padlock)
        {
            return MergeSort.ByDeparture(trains.GetAll());
        }
    }

    // Searches and retrieves the train from the same sorted array.
    // Returns null if no train has the requested departure time.
    // Time: O(n log n) overall, including sorting.
    public Train? SearchByDeparture(int minutes)
    {
        lock (padlock)
        {
            Train[] sorted = MergeSort.ByDeparture(trains.GetAll());

            int index = BinarySearch.ByDeparture(sorted, minutes);

            if (index == -1)
            {
                return null;
            }

            return sorted[index];
        }
    }

    // Updates a train's status and records its previous state.
    public bool UpdateStatus(
        string id,
        TrainStatus status,
        int delayMinutes)
    {
        lock (padlock)
        {
            Train? train = trains.Find(id);

            if (train == null || delayMinutes < 0)
            {
                return false;
            }

            undo.Record(train.Id, train.Status, train.DelayMinutes);

            train.Status = status;
            train.DelayMinutes = delayMinutes;

            notifications.Push(
                $"Train {id} status changed to {status} " +
                $"with {delayMinutes} minutes delay."
            );

            return true;
        }
    }

    // Restores a train's previous status during undo.
    public bool RestoreStatus(
        string id,
        TrainStatus status,
        int delayMinutes)
    {
        lock (padlock)
        {
            Train? train = trains.Find(id);

            if (train == null)
            {
                return false;
            }

            train.Status = status;
            train.DelayMinutes = delayMinutes;

            notifications.Push(
                $"Train {id} restored to {status}."
            );

            return true;
        }
    }
}