using System;
namespace LowerBoundUsingBinarySearch;
public class LowerBoundUsingBinarySearch
{
    public static void Main(string[] args)
    {
        int[] nums = { 3, 5, 8, 15, 19 };
        int target = 9;
        int result= BinarySearch(nums, target, 0, nums.Length - 1);
        if (result == -1)
        {
            Console.WriteLine($"The Lower Bound Of the Number is {((nums.Length-1)/2)+1}");
        }
        else
        {
            Console.WriteLine($"The Lower Bound Of the Number is {result}");
        }
    }

    public static int BinarySearch(int[] nums, int target, int low, int high)
    {
        int result=-1;
        int middle = (low + high) / 2;
        if(low>=high) return result;
        if (nums[middle] == target)
        {
            return middle;
        }
        else if (nums[middle] < target)
        {
            return BinarySearch(nums, target, middle + 1, high);
        }
        else
        {
            return BinarySearch(nums, target, low, middle - 1);
        }
    }
}