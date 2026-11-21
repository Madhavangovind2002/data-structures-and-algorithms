using System;
namespace SplitArrayWithLargestSum;
public class SplitArrayWithLargestSum
{
    public static void Main(string[] args)
    {
        int[] arr = { 5,5,5,5 };
        int k = 2;
        var result = SplitArrayByk(arr, k);
        Console.WriteLine(result);
    }

    public static int SplitArrayByk(int[] arr, int k)
    {
        int low = 0;
        int high = arr.Sum();
        while (low<=high)
        {
            int mid = low + (high - low) / 2;
            if (IsValid(arr,k,mid) > k)
            {
                low=mid+1;
            }
            else
            {
                high=mid-1;
            }
        }
        return low;
    }

    public static int IsValid(int[] arr, int k, int sum)
    {
        int subArrayCount = 1;
        int currentSum = 0;
        for (int i=0; i<arr.Length;i++)
        {
            if (currentSum + arr[i]<=sum)
            {
                currentSum+=arr[i];
            }
            else
            {
                subArrayCount++;
                currentSum = arr[i];
            }
        }
        return subArrayCount;
    }
}