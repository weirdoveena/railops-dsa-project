using RailOps.DataStructures;

namespace RailOps.Endpoints;

public static class PlatformEndpoints
{
    public static void MapPlatformEndpoints(this WebApplication app)
    {
        // TEMPORARY test routes. Delete these later.

        app.MapGet("/api/test/queue", () =>
        {
            CustomQueue<string> q = new CustomQueue<string>();
            q.Enqueue("T101");
            q.Enqueue("T102");
            q.Enqueue("T103");
            string first = q.Dequeue();
            string next = q.Peek();
            string[] rest = q.ToArray();
            return new { first, next, rest, count = q.Count, isEmpty = q.IsEmpty };
        });

        app.MapGet("/api/test/queue-empty", () =>
        {
            CustomQueue<string> q = new CustomQueue<string>();
            try
            {
                q.Dequeue();
                return "no error (this is wrong)";
            }
            catch (InvalidOperationException e)
            {
                return "caught: " + e.Message;
            }
        });

        app.MapGet("/api/test/stack", () =>
        {
            CustomStack<int> s = new CustomStack<int>();

            // 10 items is more than the starting size of 4, so the array grows twice
            for (int i = 1; i <= 10; i++)
            {
                s.Push(i);
            }

            int pop1 = s.Pop();
            int pop2 = s.Pop();
            int pop3 = s.Pop();
            int top = s.Peek();
            int[] topFirst = s.ToArray();
            return new { pop1, pop2, pop3, top, topFirst, count = s.Count, isEmpty = s.IsEmpty };
        });

        app.MapGet("/api/test/stack-empty", () =>
        {
            CustomStack<int> s = new CustomStack<int>();
            try
            {
                s.Pop();
                return "no error (this is wrong)";
            }
            catch (InvalidOperationException e)
            {
                return "caught: " + e.Message;
            }
        });
    }
}