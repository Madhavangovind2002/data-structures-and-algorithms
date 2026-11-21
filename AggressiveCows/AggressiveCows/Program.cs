using System;
namespace AggressiveCows;
public class AggressiveCows
{
    public static void Main(string[] args)
    {
        int[] coordinates = { 0, 3, 4, 7, 10, 9 };
        coordinates.Sort();
        int cows = 4;
        int result = FindMinimumDistanceBetweenCows(coordinates, cows);
        Console.WriteLine(result);
    }

    public static int FindMinimumDistanceBetweenCows(int[] coordinates, int cows)
    {
        int low = 1;
        int ans = 0;
        int high = coordinates.Max();
        while (low<high)
        {
            int mid = low + (high - low) / 2;
            if (CanPlaceCows(coordinates, cows, mid))
            {
                ans = low;
                low = mid + 1;
            }
            else
            {
                high = mid-1;
            }
        }
        return ans;
    }

    public static bool CanPlaceCows(int[] coordinates, int cows, int distance)
    {
        int count = 1;
        int lastPosition = coordinates[0];
        for (int i = 1; i < coordinates.Length; i++)
        {
            if (coordinates[i] - lastPosition >= distance)
            {
                count++;
                lastPosition = coordinates[i];
            }
        }
        if (count == cows)
        {
            return true;
        }
        return false;
    }
}