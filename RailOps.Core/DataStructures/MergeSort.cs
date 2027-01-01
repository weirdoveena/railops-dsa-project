using RailOps.Models;

namespace RailOps.DataStructures;

public static class MergeSort
{
    // Sorts trains by delay in ascending order.
    // Time: O(n log n)
    public static Train[] ByDelay(Train[] trains)
    {
        Train[] result = CopyArray(trains);
        Train[] temp = new Train[result.Length];

        Sort(result, temp, 0, result.Length - 1, true);

        return result;
    }

    // Sorts trains by departure time in ascending order.
    // Time: O(n log n)
    public static Train[] ByDeparture(Train[] trains)
    {
        Train[] result = CopyArray(trains);
        Train[] temp = new Train[result.Length];

        Sort(result, temp, 0, result.Length - 1, false);

        return result;
    }

    // Copies the original array without changing its order.
    // Time: O(n)
    private static Train[] CopyArray(Train[] trains)
    {
        Train[] copy = new Train[trains.Length];

        for (int i = 0; i < trains.Length; i++)
        {
            copy[i] = trains[i];
        }

        return copy;
    }

    // Recursively divides the array into halves.
    // Time: O(n log n)
    private static void Sort(
        Train[] trains,
        Train[] temp,
        int left,
        int right,
        bool byDelay)
    {
        if (left >= right)
        {
            return;
        }

        int mid = left + (right - left) / 2;

        Sort(trains, temp, left, mid, byDelay);
        Sort(trains, temp, mid + 1, right, byDelay);

        Merge(trains, temp, left, mid, right, byDelay);
    }

    // Merges two sorted halves.
    // Time: O(n) for the current range.
    private static void Merge(
        Train[] trains,
        Train[] temp,
        int left,
        int mid,
        int right,
        bool byDelay)
    {
        int i = left;
        int j = mid + 1;
        int k = left;

        while (i <= mid && j <= right)
        {
            int first;
            int second;

            if (byDelay)
            {
                first = trains[i].DelayMinutes;
                second = trains[j].DelayMinutes;
            }
            else
            {
                first = trains[i].DepartureMinutes;
                second = trains[j].DepartureMinutes;
            }

            if (first <= second)
            {
                temp[k] = trains[i];
                i++;
            }
            else
            {
                temp[k] = trains[j];
                j++;
            }

            k++;
        }

        while (i <= mid)
        {
            temp[k] = trains[i];
            i++;
            k++;
        }

        while (j <= right)
        {
            temp[k] = trains[j];
            j++;
            k++;
        }

        for (int p = left; p <= right; p++)
        {
            trains[p] = temp[p];
        }
    }
}