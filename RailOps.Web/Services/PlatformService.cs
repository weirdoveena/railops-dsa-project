using RailOps.Models;

namespace RailOps.Services;

public record ArriveResult(bool Ok, string Message, int? Platform, int? QueuePosition);
public record ReleaseResult(bool Ok, string Message, string? NextTrainId);

public class PlatformService
{
    public PlatformService(TrainService trains, NotificationService notifications) { }

    public ArriveResult Arrive(string trainId)
    {
        return new ArriveResult(false, "not built yet", null, null);
    }

    public ReleaseResult Release(int platformNumber)
    {
        return new ReleaseResult(false, "not built yet", null);
    }

    public Platform[] GetPlatforms() { return new Platform[0]; }
    public string[] GetWaiting() { return new string[0]; }
}