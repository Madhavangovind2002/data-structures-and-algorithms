using System;
namespace ReversingUsingRecursion;
public class ReverseUsingReversalAlgorithm
{
    public static void Main(string[] args)
    {
        int[] arr = { 10, 20, 30, 40, 50 };
        SwapInRecursive(arr, 0, arr.Length - 1);
        Console.WriteLine(string.Join(" ", arr));
    }
    public static void SwapInRecursive(int[] arr, int start, int end)
    {
        if (start == end)
        {
            return;
        }
        int temp = arr[start];
        arr[start] = arr[end];
        arr[end] = temp;
        SwapInRecursive(arr, ++start, --end);
    }
}