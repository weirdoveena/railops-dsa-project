using RailOps.Models;
using RailOps.Services;

namespace RailOps.Endpoints;

public record UpdateTrainRequest(
    string? Status,
    int DelayMinutes
);

public static class TrainEndpoints
{
    public static void MapTrainEndpoints(this WebApplication app)
    {
        // Get all trains
        app.MapGet("/api/trains", (TrainService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        // Get a train by ID
        app.MapGet("/api/trains/{id}", (string id, TrainService service) =>
        {
            Train? train = service.Find(id);

            if (train == null)
            {
                return Results.NotFound(new
                {
                    message = "Train not found."
                });
            }

            return Results.Ok(train);
        });

        // Add a new train
        app.MapPost("/api/trains", (Train train, TrainService service) =>
        {
            if (string.IsNullOrWhiteSpace(train.Id) ||
                string.IsNullOrWhiteSpace(train.Name))
            {
                return Results.BadRequest(new
                {
                    message = "Train ID and name are required."
                });
            }

            if (!service.Add(train))
            {
                return Results.BadRequest(new
                {
                    message = "Train ID already exists."
                });
            }

            return Results.Ok(new
            {
                message = "Train added successfully.",
                train
            });
        });

        // Remove a train
        app.MapDelete("/api/trains/{id}", (string id, TrainService service) =>
        {
            if (!service.Remove(id))
            {
                return Results.NotFound(new
                {
                    message = "Train not found."
                });
            }

            return Results.Ok(new
            {
                message = "Train removed successfully."
            });
        });

        // Update train status
        app.MapPost("/api/trains/{id}/status",
            (string id, UpdateTrainRequest request, TrainService service) =>
        {
            if (string.IsNullOrWhiteSpace(request.Status) ||
                !Enum.TryParse<TrainStatus>(
                    request.Status, true, out TrainStatus status) ||
                !Enum.IsDefined(typeof(TrainStatus), status))
            {
                return Results.BadRequest(new
                {
                    message = "Invalid train status."
                });
            }

            if (request.DelayMinutes < 0)
            {
                return Results.BadRequest(new
                {
                    message = "Delay cannot be negative."
                });
            }

            if (!service.UpdateStatus(id, status, request.DelayMinutes))
            {
                return Results.NotFound(new
                {
                    message = "Train not found."
                });
            }

            return Results.Ok(new
            {
                message = "Train status updated successfully.",
                trainId = id,
                status,
                delayMinutes = request.DelayMinutes
            });
        });

        // Sort trains by delay using Merge Sort
        app.MapGet("/api/trains/sort/delay", (TrainService service) =>
        {
            return Results.Ok(service.GetSortedByDelay());
        });

        // Sort trains by departure using Merge Sort
        app.MapGet("/api/trains/sort/departure", (TrainService service) =>
        {
            return Results.Ok(service.GetSortedByDeparture());
        });

        // Search trains using Binary Search
        app.MapGet("/api/trains/search/departure",
            (int minutes, TrainService service) =>
        {
            Train? train = service.SearchByDeparture(minutes);

            if (train == null)
            {
                return Results.NotFound(new
                {
                    message = "No train found at this departure time."
                });
            }

            return Results.Ok(new
            {
                train
            });
        });
    }
}