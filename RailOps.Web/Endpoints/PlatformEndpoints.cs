using RailOps.Models;
using RailOps.Services;

namespace RailOps.Endpoints;

public static class PlatformEndpoints
{
    public static void MapPlatformEndpoints(this WebApplication app)
    {
        // TEMPORARY test routes. Delete these later.

        // Adds three notifications and returns the newest two.
        app.MapGet("/api/test/notifications", (NotificationService n) =>
        {
            n.Push("Train T101 is now delayed");
            n.Push("Incident 1 reported on T102");
            n.Push("Platform 2 assigned to T103");
            return n.GetLatest(2);
        });

        // Only reads the latest 10, without adding anything.
        app.MapGet("/api/test/notifications-read", (NotificationService n) =>
        {
            return n.GetLatest(10);
        });

        // Records two status changes, then undoes three times.
        app.MapGet("/api/test/undo", (UndoService u) =>
        {
            u.Record("T101", TrainStatus.OnTime, 0);
            u.Record("T101", TrainStatus.Delayed, 15);
            UndoRecord? first = u.Undo();
            UndoRecord? second = u.Undo();
            UndoRecord? third = u.Undo();
            return new { first, second, third };
        });
    }
}