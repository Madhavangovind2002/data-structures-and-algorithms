using System;
namespace MaximumDaysNeededToShipWeight;
public class MaximumDaysNeededToShipWeight 
{
    public static void Main(string[] args)
    {
        int[] weights = { 1, 2, 3, 4, 5 };
        int days = 2;
        int result = FindMinimumCapacityOfContainerToShipWithinGivenDay(weights, days);
        Console.WriteLine(result);
    }
    public static int FindMinimumCapacityOfContainerToShipWithinGivenDay(int[] weights, int target)
    {
        int low = weights.Max();
        int high = weights.Sum();
        while (low<high)
        {
            int mid = low + (high - low) / 2;
            int daysRequiredForCurrentCapacity = CheckIfPossibleToShipWithinGivenDaya(weights, target, mid);
            if (daysRequiredForCurrentCapacity <= target)
            {
                high = mid;
            }
            else
            {
                low = mid+1;
            }
        }
        return low;
    }

    public static int CheckIfPossibleToShipWithinGivenDaya(int[] weights, int target, int maximumContainerLoad)
    {
        int days = 1;
        int currentLoad = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            currentLoad += weights[i];
            if (currentLoad>maximumContainerLoad)
            {
                days++;
                currentLoad = weights[i];
            }
        }
        
        return days;
    }
}
