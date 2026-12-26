namespace RailOps.Models;

public class Platform
{
    public int Number { get; set; }
    public string? TrainId { get; set; }     // null means the platform is free

    public Platform(int number)
    {
        Number = number;
        TrainId = null;
    }

    public bool IsFree
    {
        get { return TrainId == null; }
    }
}