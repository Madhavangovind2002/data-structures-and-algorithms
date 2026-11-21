using System;
namespace FindHowManyTimesArrayIsRotated;
public class FindHowManyTimesArrayIsRotated 
{
    public static void Main(string[] args)
    {
        int[] nums = { 5 ,6 ,7 ,1 ,2 ,3 ,4 };
        int rotations = CountRotations(nums);
        Console.WriteLine($"The array is rotated {rotations} times.");
    }

    public static int CountRotations(int[] nums)
    {
        // In this we are using the same method which we use to find the small element where we will have the index 
        //of the small element. we subtract the small element index from the total length to find out the number of rotations.
        int rotations =0;
        int left = 0;
        int right= nums.Length - 1;
        while (left<right)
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
        rotations = nums.Length-left;
        return rotations;
    }
}
