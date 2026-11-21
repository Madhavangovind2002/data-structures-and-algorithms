using System;
namespace FirstAndLastOccurenceOfTarget;
public class FirstAndLastOccurenceOfElementInArray
{
    public static void Main(string[] args)
    {
        int[] arr = { 5, 7, 7, 8, 8, 10 };
        //In this approach first we search throughout the left part of the array and then we search in the rigt part of the array to find the first and last occurence.
        //If we seperate the first and last occurrrence then we get the toatl count of the given number in the array.
        var firstOccurence = GetFirstOccurenceOfElementInArray(arr, 8);
        var lastOccurence = GetLastOccurenceOfElementInArray(arr, 8);
        Console.Write($"The First of Number is {firstOccurence} and Last Occurence of Number is {lastOccurence}");
    }

    public static int GetFirstOccurenceOfElementInArray(int[] arr, int target)
    {
        int result = -1;
        int left = 0;
        int count = 0;
        int right = arr.Length-1;
        while (left<=right && arr.Length>0)
        {
            int mid = (left + right) / 2;
            if (arr[mid] == target)
            {
                result = mid;
                right = mid-1;
            }
            else if (arr[mid] > target)
            {
                right=mid - 1;
            }
            else if (arr[mid] < target)
            {
                left=mid + 1;
            }
        }
        return result;
    }

    public static int GetLastOccurenceOfElementInArray(int[] arr, int target)
    {
        int result = -1;
        int left = 0;
        int count = 0;
        int right = arr.Length - 1;
        while (left <= right && arr.Length > 0)
        {
            int mid = (left + right) / 2;
            if (arr[mid] == target)
            {
                result= mid;
                left = mid+1;
            }
            else if (arr[mid] > target)
            {
                right = mid - 1;
            }
            else if (arr[mid] < target)
            {
                left = mid + 1;
            }
        }
        return result;
    }
}