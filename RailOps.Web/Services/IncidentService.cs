
using RailOps.Models;
using RailOps.DataStructures;

namespace RailOps.Services;

public class IncidentService
{
    private MinHeap heap;
    private TrainService trains;
    private NotificationService notifications;

    private int nextIncidentId;

    // Array for resolved incidents.
    private Incident[] resolved;
    private int resolvedCount;

    // Constructor
    public IncidentService(
        TrainService trains,
        NotificationService notifications)
    {
        this.trains = trains;
        this.notifications = notifications;

        heap = new MinHeap();

        resolved = new Incident[5];
        resolvedCount = 0;

        nextIncidentId = 1;

        // Load sample incidents using available trains.
        PreloadSamples();
    }

    // Loads up to three sample incidents.
    private void PreloadSamples()
    {
        Train[] availableTrains = trains.GetAll();

        if (availableTrains.Length > 0)
        {
            Report(
                availableTrains[0].Id,
                "Signal communication issue",
                2
            );
        }

        if (availableTrains.Length > 1)
        {
            Report(
                availableTrains[1].Id,
                "Track inspection required",
                3
            );
        }

        if (availableTrains.Length > 2)
        {
            Report(
                availableTrains[2].Id,
                "Critical engine failure",
                1
            );
        }
    }

    // Reports a new incident.
    // Time Complexity: O(log n)
    public Incident? Report(
        string trainId,
        string description,
        int severity)
    {
        // Validate train ID.
        if (string.IsNullOrWhiteSpace(trainId))
        {
            return null;
        }

        // Validate description.
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        // Validate severity.
        if (severity < 1 || severity > 3)
        {
            return null;
        }

        // Check whether the train exists.
        if (!trains.Contains(trainId))
        {
            return null;
        }

        // Create a new incident.
        Incident incident = new Incident(
            nextIncidentId,
            trainId.Trim(),
            description.Trim(),
            severity
        );

        nextIncidentId++;

        // Insert into the Min Heap.
        heap.Insert(incident);

        // Send notification.
        notifications.Push(
            $"New incident #{incident.Id} reported for train {trainId}."
        );

        return incident;
    }

    // Returns the next incident without removing it.
    // Time Complexity: O(1)
    public Incident? PeekNext()
    {
        return heap.PeekMin();
    }

    // Handles the highest-priority incident.
    // Time Complexity: O(log n) amortized
    public Incident? HandleNext()
    {
        if (heap.IsEmpty)
        {
            return null;
        }

        // Remove the highest-priority incident.
        Incident? incident = heap.ExtractMin();

        if (incident == null)
        {
            return null;
        }

        // Mark it as resolved.
        incident.Status = IncidentStatus.Resolved;

        // Resize history array if full.
        if (resolvedCount == resolved.Length)
        {
            ResizeResolved();
        }

        // Save in resolved history.
        resolved[resolvedCount] = incident;
        resolvedCount++;

        // Send notification.
        notifications.Push(
            $"Incident #{incident.Id} for train {incident.TrainId} resolved."
        );

        return incident;
    }

    // Doubles the resolved history array.
    // Time Complexity: O(n)
    private void ResizeResolved()
    {
        Incident[] newResolved =
            new Incident[resolved.Length * 2];

        for (int i = 0; i < resolvedCount; i++)
        {
            newResolved[i] = resolved[i];
        }

        resolved = newResolved;
    }

    // Returns pending incidents in priority order.
    // Original heap remains unchanged.
    // Time Complexity: O(n log n)
    public Incident[] GetPending()
    {
        // Create a temporary heap.
        MinHeap temporaryHeap = new MinHeap();

        // Copy all pending incidents.
        Incident[] current = heap.ToArray();

        for (int i = 0; i < current.Length; i++)
        {
            temporaryHeap.Insert(current[i]);
        }

        // Extract incidents in priority order.
        Incident[] result = new Incident[temporaryHeap.Count];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = temporaryHeap.ExtractMin()!;
        }

        return result;
    }

    // Returns a copy of resolved history.
    // Time Complexity: O(n)
    public Incident[] GetResolved()
    {
        Incident[] result = new Incident[resolvedCount];

        for (int i = 0; i < resolvedCount; i++)
        {
            result[i] = resolved[i];
        }

        return result;
    }
}
