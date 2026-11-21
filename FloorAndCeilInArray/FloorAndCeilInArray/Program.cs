using System;
namespace FloorAndCeilInArray;
public class FloorAndCeilInArray
{
    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 8, 10, 10, 12, 19 };
        int target= 5;
        int floor =FloorOFNumberInArray(arr, 0, arr.Length-1, target);
        int ceil =CeilOfNumberInArray(arr, 0, arr.Length-1, target);
        Console.WriteLine($"Floor of the Target is{floor}");
        Console.WriteLine($"Ceil of the Target is{ceil}");
    }

    public static int FloorOFNumberInArray(int[]nums, int left, int right, int target)
    {
        int ans=-1;
        while (left<=right)
        {
            int mid = (right + left) / 2;
            if (nums[mid] == target) return mid;
            else if (nums[mid]>target)
            {
                 right=mid - 1;
            }
            else if (nums[mid]<target)
            {
                 ans=mid;
                 left=mid + 1;
            }

        }
        return ans;
    }

    public static int CeilOfNumberInArray(int[]nums, int left, int right, int target)
    {
        int ans=-1;
        while (left<=right)
        {
            int mid = (right + left) / 2;
            if (nums[mid] == target) return mid;
            else if (nums[mid]<target)
            {
                 left=mid + 1;
            }
            else if (nums[mid]>target)
            {
                 ans=mid;
                 right=mid - 1;
            }

        }
        return ans;
    }
}