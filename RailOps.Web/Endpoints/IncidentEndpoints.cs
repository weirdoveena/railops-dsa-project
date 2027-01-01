
using RailOps.Services;
using RailOps.Models;

namespace RailOps.Endpoints;

public static class IncidentEndpoints
{
    public static void MapIncidentEndpoints(this WebApplication app)
    {
        app.MapPost("/api/incidents", (ReportIncidentRequest request, IncidentService incidents) =>
        {
            Incident? incident = incidents.Report(
                request.TrainId,
                request.Description,
                request.Severity
            );

            if (incident == null)
            {
                return Results.BadRequest(new
                {
                    message = "Invalid train ID, description or severity."
                });
            }

            return Results.Ok(incident);
        });

        app.MapGet("/api/incidents/pending",
            (IncidentService incidents) =>
                Results.Ok(incidents.GetPending()));

        app.MapGet("/api/incidents/next", (IncidentService incidents) =>
        {
            Incident? incident = incidents.PeekNext();

            if (incident == null)
            {
                return Results.NotFound(new
                {
                    message = "No pending incidents."
                });
            }

            return Results.Ok(incident);
        });

        app.MapPost("/api/incidents/handle-next",
            (IncidentService incidents) =>
            {
                Incident? incident = incidents.HandleNext();

                if (incident == null)
                {
                    return Results.BadRequest(new
                    {
                        message = "There are no incidents to handle."
                    });
                }

                return Results.Ok(incident);
            });

        app.MapGet("/api/incidents/resolved",
            (IncidentService incidents) =>
                Results.Ok(incidents.GetResolved()));
    }
}

public record ReportIncidentRequest(
    string TrainId,
    string Description,
    int Severity
);
