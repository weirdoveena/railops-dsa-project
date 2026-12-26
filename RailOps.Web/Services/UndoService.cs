using RailOps.DataStructures;
using RailOps.Models;

namespace RailOps.Services;

// What a train looked like before its status was changed.
public record UndoRecord(string TrainId, TrainStatus OldStatus, int OldDelayMinutes);

// Remembers old train statuses in a stack, so the latest change is undone first.
public class UndoService
{
    private CustomStack<UndoRecord> stack = new CustomStack<UndoRecord>();
    private object padlock = new object();

    // Called by TrainService just before it changes a train. Time: O(1) on average
    public void Record(string trainId, TrainStatus oldStatus, int oldDelayMinutes)
    {
        lock (padlock)
        {
            stack.Push(new UndoRecord(trainId, oldStatus, oldDelayMinutes));
        }
    }

    // Takes the most recent record off the stack, or returns null if there is none. Time: O(1)
    public UndoRecord? Undo()
    {
        lock (padlock)
        {
            if (stack.IsEmpty)
            {
                return null;
            }
            return stack.Pop();
        }
    }
}