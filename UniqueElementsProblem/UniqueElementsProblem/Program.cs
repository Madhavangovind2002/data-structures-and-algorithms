using System;
namespace DuplicateSortedArray;

class DuplicateSortedArray
{
    public static int[] RemoveDuplicates(int[] nums)
    {
        int p1=0;
        int p2=p1+1;
        while (p2<nums.Length)
        {
            if (nums[p1] == nums[p2])
            {
                p2++;
            }
            else if (nums[p1] != nums[p2])
            {
                p1++;
                nums[p1] = nums[p2];
                p2++;
            }
        }
        Console.WriteLine("Length of unique elements: " + (p1 + 1));
        return nums;
    }
    static void Main(string[] args)
    {
        int[] nums = { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 };
        int[] result = RemoveDuplicates(nums);
        Console.WriteLine("Unique elements: " + string.Join(", ", result));
    }
}