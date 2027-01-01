using RailOps.Models;

namespace RailOps.DataStructures;

public static class BinarySearch
{
    // Searches for a departure time in a sorted array.
    // Returns the index of the matching train, or -1 if not found.
    // Time: O(log n)
    public static int ByDeparture(Train[] trains, int minutes)
    {
        int left = 0;
        int right = trains.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            int departure = trains[mid].DepartureMinutes;

            if (departure == minutes)
            {
                return mid;
            }

            if (departure < minutes)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return -1;
    }
}