using RailOps.Models;

namespace RailOps.Services;

public class TrainService
{
    public TrainService(UndoService undo, NotificationService notifications) { }

    public bool Add(Train train) { return false; }
    public bool Remove(string id) { return false; }
    public Train? Find(string id) { return null; }
    public bool Contains(string id) { return false; }
    public Train[] GetAll() { return new Train[0]; }
    public Train[] GetSortedByDelay() { return new Train[0]; }
    public Train[] GetSortedByDeparture() { return new Train[0]; }
    public int SearchByDeparture(int minutes) { return -1; }
    public bool UpdateStatus(string id, TrainStatus status, int delayMinutes) { return false; }
    public bool RestoreStatus(string id, TrainStatus status, int delayMinutes) { return false; }
}