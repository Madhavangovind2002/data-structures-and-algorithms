using System;
namespace UpperNoundUsingBinarySearch;
public class UpperBoundUsingBinarySearch
{
    public static void Main(string[] args)
    {
        int[] nums = { 3, 5, 8, 9, 15, 19 };
        int target = 15;
        int result = FindUpperBound(nums, 0, nums.Length - 1, target);
        Console.WriteLine($"The upper bound of {target} is at index: {result}");
    }

    public static int FindUpperBound(int[] nums,int left, int right, int target)
    {
        if(left>=right) return -1;
        int middle = (left + right) / 2;
        if (nums[middle+1]>=target )
        {
            return middle+1;
        }
        else if (nums[middle]<target)
        {
            return FindUpperBound(nums, middle+1, right, target);
        }
        else
        {
            return FindUpperBound(nums, left, middle, target);
        }
    }
}