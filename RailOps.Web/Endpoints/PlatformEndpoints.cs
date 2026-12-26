using RailOps.DataStructures;

namespace RailOps.Endpoints;

public static class PlatformEndpoints
{
    public static void MapPlatformEndpoints(this WebApplication app)
    {
        // TEMPORARY test routes for CustomQueue. Delete these later.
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
    }
}