using RailOps.Models;

namespace RailOps.Services;

public record UndoRecord(string TrainId, TrainStatus OldStatus, int OldDelayMinutes);

public class UndoService
{
    public void Record(string trainId, TrainStatus oldStatus, int oldDelayMinutes) { }

    public UndoRecord? Undo()
    {
        return null;
    }
}