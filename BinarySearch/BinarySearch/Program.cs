using System;
namespace BinarySearch;
public class BinarySearch 
{
    public static void Main(string[] args)
    {
        int[] nums = { 2, 3, 4, 10, 40 };
        var result=BinarySearchToFindIndex(nums, 0, nums.Length - 1, 10);
        Console.WriteLine(result);
    }

    public static int BinarySearchToFindIndex(int[] nums, int left, int right, int numtoFind)
    {
        int result = -1;
        int middle = (left + right)/ 2;
        if (left<=right)
        {
            if (nums[middle] == numtoFind)
                return middle;
            else if (numtoFind > nums[middle])
                return BinarySearchToFindIndex(nums, middle + 1, right, numtoFind);
            else
                return BinarySearchToFindIndex(nums, left, middle - 1, numtoFind);
        }
        return result;
    }
}
