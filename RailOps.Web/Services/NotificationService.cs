using RailOps.DataStructures;

namespace RailOps.Services;

// Keeps the latest notifications in a stack, so the newest one is always on top.
public class NotificationService
{
    private CustomStack<string> stack = new CustomStack<string>();

    // The website can handle several requests at the same time,
    // so only one request at a time may touch the stack.
    private object padlock = new object();

    // Adds a notification with the time in front of it. Time: O(1) on average
    public void Push(string message)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");

        lock (padlock)
        {
            stack.Push(time + "  " + message);
        }
    }

    // Returns up to "count" notifications, newest first. Time: O(n)
    public string[] GetLatest(int count)
    {
        lock (padlock)
        {
            string[] all = stack.ToArray();   // newest first

            if (count < 0)
            {
                count = 0;
            }
            if (count > all.Length)
            {
                count = all.Length;
            }

            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = all[i];
            }
            return result;
        }
    }
}