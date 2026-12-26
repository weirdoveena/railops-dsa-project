namespace RailOps.Services;

public record TrackInfo(string A, string B, int Distance, bool Blocked);
public record RouteResult(bool Found, string[] Path, int TotalDistance, string Message);

public class RoutingService
{
    public RoutingService(NotificationService notifications) { }

    public string[] GetStations() { return new string[0]; }
    public TrackInfo[] GetTracks() { return new TrackInfo[0]; }

    public RouteResult FindRoute(string from, string to)
    {
        return new RouteResult(false, new string[0], 0, "not built yet");
    }

    public bool BlockTrack(string a, string b) { return false; }
    public bool UnblockTrack(string a, string b) { return false; }
}