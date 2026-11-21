using System;
namespace KuKooEatingBananaUsingBinarySearch;
class KuKooEatingBanana
{
    public static void Main(string[] args)
    {
        int[] pileOfBanans = { 7, 15, 6, 3 };
        int totalHours = 8;
        var result = GetMinimumEatingSpeed(pileOfBanans, totalHours);
        Console.WriteLine(result);
    }

    public static int GetMinimumEatingSpeed(int[] nums, int totalHours)
    {
        int left = 1;
        int right = totalHours;
        int result = 0;
        while (left<=right)
        {
            int middle = (left + right) / 2;

            if(GetTotalHours(nums, middle) <= totalHours)
            {
                result= middle;
                right = middle - 1;
            }
            else
            {
                left = middle + 1;
            }
        }
        return result;
    }

    public static int GetTotalHours(int[] nums, int eatingSpeed)
    {
        int totalHours = 0;
        foreach (int pile in nums)
        {
            totalHours += (pile + eatingSpeed - 1) / eatingSpeed; // This is a common way to calculate the ceiling of an integer division
        }
        return totalHours;
    }
}