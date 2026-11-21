using System;
namespace FindMinimumInRotatedSorteddArray;

public class FindMinimumInRotatedSorteddArray
{
    public static void Main(string[] args)
    {
        int[] nums = new int[] { 3, 4, 5, 1, 2 };
        var result = Search(nums);
        if (result != -1)
            Console.WriteLine($"Smallest Element in the Array is {nums[result]}");
        else
            Console.WriteLine($"Element not found in the Array");
    }
    public static int Search(int[] nums)
    {
        int result = -1;
        int left = 0;
        int right = nums.Length - 1;
        while (left <right)
        {
            int mid = (left + right) / 2;
            if (nums[mid] > nums[right])
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }
        return left;
    }
}