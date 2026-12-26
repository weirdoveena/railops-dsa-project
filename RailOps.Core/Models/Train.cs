namespace RailOps.Models;

public enum TrainStatus { OnTime, Delayed, Cancelled }

public class Train
{
    public string Id { get; set; }
    public string Name { get; set; }
    public TrainStatus Status { get; set; }
    public int DelayMinutes { get; set; }
    public int DepartureMinutes { get; set; }   // minutes after midnight, 08:30 = 510

    public Train(string id, string name, int departureMinutes)
    {
        Id = id;
        Name = name;
        DepartureMinutes = departureMinutes;
        Status = TrainStatus.OnTime;
        DelayMinutes = 0;
    }
}