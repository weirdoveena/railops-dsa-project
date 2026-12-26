using RailOps.Services;

namespace RailOps.Endpoints;

public record ArriveRequest(string? TrainId);

public static class PlatformEndpoints
{
    public static void MapPlatformEndpoints(this WebApplication app)
    {
        // Platforms and the waiting queue
        app.MapGet("/api/platforms", (PlatformService service) =>
        {
            return Results.Ok(new
            {
                platforms = service.GetPlatforms(),
                waiting = service.GetWaiting()
            });
        });

        // A train arrives
        app.MapPost("/api/platforms/arrive", (ArriveRequest request, PlatformService service) =>
        {
            if (string.IsNullOrWhiteSpace(request.TrainId))
            {
                return Results.BadRequest(new { message = "trainId is required." });
            }

            ArriveResult result = service.Arrive(request.TrainId);
            if (!result.Ok)
            {
                return Results.BadRequest(new { message = result.Message });
            }
            return Results.Ok(result);
        });

        // A train leaves a platform
        app.MapPost("/api/platforms/{number}/release", (int number, PlatformService service) =>
        {
            ReleaseResult result = service.Release(number);
            if (!result.Ok)
            {
                return Results.BadRequest(new { message = result.Message });
            }
            return Results.Ok(result);
        });

        // Latest notifications, newest first (default 10)
        app.MapGet("/api/notifications", (int? count, NotificationService notifications) =>
        {
            int howMany = count ?? 10;
            return Results.Ok(notifications.GetLatest(howMany));
        });

        // Undo the last train status change
        app.MapPost("/api/undo", (UndoService undo, TrainService trains, NotificationService notifications) =>
        {
            UndoRecord? record = undo.Undo();
            if (record == null)
            {
                return Results.BadRequest(new { message = "Nothing to undo." });
            }

            bool restored = trains.RestoreStatus(record.TrainId, record.OldStatus, record.OldDelayMinutes);
            if (!restored)
            {
                return Results.BadRequest(new { message = "Could not restore train " + record.TrainId + "." });
            }

            notifications.Push("Undo: " + record.TrainId + " restored to " + record.OldStatus + " (" + record.OldDelayMinutes + " min delay)");
            return Results.Ok(new
            {
                message = "Undone: " + record.TrainId + " is back to " + record.OldStatus + ".",
                trainId = record.TrainId,
                status = record.OldStatus,
                delayMinutes = record.OldDelayMinutes
            });
        });
    }
}