using System;
namespace MergeSortSolution;

public class MergeSortSolution 
{
    public void MergeArray(int[] arr, int low, int mid, int high)
    {
        List<int> list = new List<int>();
        int left = low;
        int right = mid+1;
        while (left <= mid && right<=high)
        {
            if (arr[left] <= arr[right])
            {
                list.Add(arr[left]);
                left++;
            }
            else
            {
                list.Add(arr[right]);
                right++;
            }
        }
        while (left<=mid)
        {
            list.Add((int)arr[left]);
            left++;
        }
        while (right<=high)
        {
            list.Add(((int)arr[right]));
            right++;
        }
        for (int i=low;i<=high;i++)
        {
            arr[i] = list[i-low];
        }
    }
    public void MergeSort(int[]arr, int low, int high)
    {
        if(high<=low)
            return;
        int mid = (low + high) / 2;
        MergeSort(arr, low, mid);
        MergeSort(arr, mid+1, high);
        MergeArray(arr, low, mid, high);
    }
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the total Number of elements in the array");
        int.TryParse(Console.ReadLine(), out var size);
        int[] arr= new int[size];
        for (int i=0;i<size;i++)
        {
            int.TryParse(Console.ReadLine(), out var number);
            arr[i]=number;
        }
        MergeSortSolution mergeSortSolution= new MergeSortSolution();
        mergeSortSolution.MergeSort(arr, 0, size-1);
        for (int i=0;i<size;i++)
        {
            Console.Write(arr[i]);
        }
    }
}

