using System;
namespace SamllestPossibleDivisorWithinGivenTarget;
public class SamllestPossibleDivisorWithinGivenTarget
{
    public static void Main(string[] args)
    {
        int[] arr = { 8, 4, 2, 3 };
        int limit = 10;
        var result = SmallestDivisor(arr, limit);
        Console.WriteLine(result);
    }

    public static int SmallestDivisor(int[] arr, int target)
    {
        int result = 0;
        int left = 1;
        int right = target;
        while (left<=right)
        {
            int mid = left + (right - left) / 2;
            if(SumOfAllQuotients(arr, mid) <= target)
            {
                result = mid;
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
            }
        }
        return result;  
    }

    public static int SumOfAllQuotients(int[] arr, int divisor)
    {
        int sum = 0;
        foreach(int num in arr)
        {
            int result=(int)Math.Ceiling((double)num / divisor);
            sum += result;
        }
        return sum;
    }
}