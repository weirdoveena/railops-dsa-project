using RailOps.Models;

namespace RailOps.Services;

public class IncidentService
{
    public IncidentService(TrainService trains, NotificationService notifications) { }

    public Incident? Report(string trainId, string description, int severity) { return null; }
    public Incident? PeekNext() { return null; }
    public Incident? HandleNext() { return null; }
    public Incident[] GetPending() { return new Incident[0]; }
    public Incident[] GetResolved() { return new Incident[0]; }
}