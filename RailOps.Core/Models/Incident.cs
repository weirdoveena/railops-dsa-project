namespace RailOps.Models;

public enum IncidentStatus { New, Acknowledged, Resolved }

public class Incident
{
    public int Id { get; set; }
    public string TrainId { get; set; }
    public string Description { get; set; }
    public int Severity { get; set; }        // 1 = Critical, 2 = Moderate, 3 = Low
    public IncidentStatus Status { get; set; }

    public Incident(int id, string trainId, string description, int severity)
    {
        Id = id;
        TrainId = trainId;
        Description = description;
        Severity = severity;
        Status = IncidentStatus.New;
    }
}