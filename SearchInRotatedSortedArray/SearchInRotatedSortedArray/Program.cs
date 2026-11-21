using System;
namespace SearchInRotatedSortedArray;
public class SearchInRotatedSortedArray
{
    public static void Main(string[]args)
    {
        int[] nums = { 4, 5, 6, 7, 0, 1, 2 };
        var result = SearchInSortedRotatedArray(nums, 0);
        Console.WriteLine(result);
    }

    public static int SearchInSortedRotatedArray(int[]nums, int target)
    {
        int result = -1;
        int left = 0;
        int right = nums.Length - 1;
        while (left<=right)
        {
            int middle = (left+right)/2;
            if (nums[middle]==target)
            {
                result = middle;
                break;
            }
            else if (nums[left] <= nums[middle])
            {
                if (nums[left]<=target && target<nums[middle])
                {
                    right = middle - 1;
                }
                else
                {
                    left = middle + 1;
                }
            }
            else 
            {
                if (nums[middle]<target && target<=nums[right])
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }
        }
        return result;
    }
}