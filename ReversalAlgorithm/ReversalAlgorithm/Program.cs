using System;
namespace ReversalAlgorithm;
public class ReversalAlgorithm
{
    public static void Main()
    {
        int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int digitsToRotate = 3; // Number of positions to rotate\
        Console.WriteLine("Enter the rotation direction (left/right): ");
        ReversalAlgorithm ra = new ReversalAlgorithm();
        string roatation= Console.ReadLine();
        if (string.Equals(roatation,"left",StringComparison.InvariantCultureIgnoreCase))
        {
            //In this first we are rotating left part and then the right part and then the whole array
            ra.ReverseArray(array, 0, digitsToRotate - 1);
            ra.ReverseArray(array, digitsToRotate, array.Length - 1);
            ra.ReverseArray(array, 0, array.Length - 1);
        }
        else
        {
            //In this first we are rotating right part and then the left part and then the whole array
            ra.ReverseArray(array, 0, array.Length - digitsToRotate - 1);
            ra.ReverseArray(array, array.Length - digitsToRotate, array.Length - 1);
            ra.ReverseArray(array, 0, array.Length - 1);
        }
        Console.WriteLine(string.Join(",",array));
    }
    public void ReverseArray(int[] arr, int start, int end)
    {
        int mid = (start + end) / 2;
        while (start<=mid && end>mid)
        {
            int temp = arr[start];
            arr[start] = arr[end];
            arr[end] = temp;
            start++;
            end--;
        }
    }
}