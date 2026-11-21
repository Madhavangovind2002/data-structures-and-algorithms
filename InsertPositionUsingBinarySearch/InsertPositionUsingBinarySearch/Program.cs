using System;
namespace InsertPositionUsingBinarySearch;
public class InsertPositionUsingBinarySearch
{
    public static void Main(string[] args)
    {
        int[] nums = { 3, 4, 4, 7, 8, 10 };
        int target = 5;
        int result = SearchInsert(nums, target, 0, nums.Length - 1);
        Console.WriteLine(result);
    }

    public static int SearchInsert(int[] nums, int target, int left, int right)
    {
        int mid = (left + right) / 2;
        int ans = nums.Length - 1;
        if(left>=right) return left;
        if (nums[mid]>=target)
        {
            ans = mid;
            return SearchInsert(nums, target, left, mid-1);
        }
        else
        {
             return SearchInsert(nums, target, mid + 1, right);
        }
        return ans;
    }
}