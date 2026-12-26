using RailOps.DataStructures;
using RailOps.Models;

namespace RailOps.Services;

public record ArriveResult(bool Ok, string Message, int? Platform, int? QueuePosition);
public record ReleaseResult(bool Ok, string Message, string? NextTrainId);

// Manages 3 platforms and a waiting queue of trains (first come, first served).
public class PlatformService
{
    private const int PlatformCount = 3;

    private TrainService trains;
    private NotificationService notifications;
    private Platform[] platforms;                       // the 3 platforms
    private CustomQueue<string> waiting = new CustomQueue<string>();   // train ids waiting for a free platform
    private object padlock = new object();              // one request at a time

    // TEMPORARY: while TrainService is still empty this is false.
    // On Day 4, when member 131 has pushed the real TrainService, change it to true.
    private bool checkTrainExists = false;

    public PlatformService(TrainService trains, NotificationService notifications)
    {
        this.trains = trains;
        this.notifications = notifications;

        platforms = new Platform[PlatformCount];
        for (int i = 0; i < PlatformCount; i++)
        {
            platforms[i] = new Platform(i + 1);         // platform numbers 1, 2, 3
        }
    }

    // A train arrives: it gets a free platform, or joins the queue if all are taken.
    // Time: O(p + q) where p = number of platforms and q = trains waiting
    public ArriveResult Arrive(string trainId)
    {
        trainId = trainId.Trim().ToUpper();

        lock (padlock)
        {
            if (trainId == "")
            {
                return new ArriveResult(false, "Please enter a train id.", null, null);
            }

            if (checkTrainExists && !trains.Contains(trainId))
            {
                return new ArriveResult(false, "Train " + trainId + " does not exist.", null, null);
            }

            // Already on a platform?
            for (int i = 0; i < platforms.Length; i++)
            {
                if (platforms[i].TrainId == trainId)
                {
                    return new ArriveResult(false, trainId + " is already on platform " + platforms[i].Number + ".", null, null);
                }
            }

            // Already waiting in the queue?
            string[] inQueue = waiting.ToArray();
            for (int i = 0; i < inQueue.Length; i++)
            {
                if (inQueue[i] == trainId)
                {
                    return new ArriveResult(false, trainId + " is already waiting in the queue.", null, null);
                }
            }

            // Is a platform free?
            for (int i = 0; i < platforms.Length; i++)
            {
                if (platforms[i].IsFree)
                {
                    platforms[i].TrainId = trainId;
                    notifications.Push(trainId + " assigned to platform " + platforms[i].Number);
                    return new ArriveResult(true, trainId + " assigned to platform " + platforms[i].Number + ".", platforms[i].Number, null);
                }
            }

            // All platforms are taken, so the train joins the back of the queue.
            waiting.Enqueue(trainId);
            int position = waiting.Count;
            notifications.Push(trainId + " is waiting for a platform (position " + position + ")");
            return new ArriveResult(true, "All platforms are taken. " + trainId + " is waiting at position " + position + ".", null, position);
        }
    }

    // A train leaves a platform. The first waiting train (if any) takes its place.
    // Time: O(1) for the queue step
    public ReleaseResult Release(int platformNumber)
    {
        lock (padlock)
        {
            if (platformNumber < 1 || platformNumber > platforms.Length)
            {
                return new ReleaseResult(false, "Platform " + platformNumber + " does not exist.", null);
            }

            Platform platform = platforms[platformNumber - 1];

            if (platform.IsFree)
            {
                return new ReleaseResult(false, "Platform " + platformNumber + " is already free.", null);
            }

            string leaving = platform.TrainId ?? "";
            platform.TrainId = null;
            notifications.Push(leaving + " left platform " + platformNumber);

            if (waiting.IsEmpty)
            {
                return new ReleaseResult(true, leaving + " left platform " + platformNumber + ". No trains are waiting.", null);
            }

            string next = waiting.Dequeue();            // the train that waited longest
            platform.TrainId = next;
            notifications.Push(next + " moved from the queue to platform " + platformNumber);
            return new ReleaseResult(true, leaving + " left platform " + platformNumber + ". " + next + " moved in from the queue.", next);
        }
    }

    // Returns a copy of the platforms, so nobody can change the real ones. Time: O(p)
    public Platform[] GetPlatforms()
    {
        lock (padlock)
        {
            Platform[] copy = new Platform[platforms.Length];
            for (int i = 0; i < platforms.Length; i++)
            {
                copy[i] = new Platform(platforms[i].Number);
                copy[i].TrainId = platforms[i].TrainId;
            }
            return copy;
        }
    }

    // Train ids waiting for a platform, front of the queue first. Time: O(q)
    public string[] GetWaiting()
    {
        lock (padlock)
        {
            return waiting.ToArray();
        }
    }
}