using System;
namespace MergeSort;

public class MergeSort 
{
     static void Main(string[]args)
    {
        MergeSort sort = new MergeSort();
        int[] arrayToSort = { 13, 46 , 4, 52, 20, 9};
        Console.WriteLine("Before Sorting");
        foreach (int i in arrayToSort)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine("After Sorting");
        sort.MergeSortFunction(arrayToSort, 0, arrayToSort.Length - 1);
        Console.WriteLine(arrayToSort);
    }
    public void MergeSortFunction(int[] arr, int low, int high)
    {
        if (low == high) return ;
        int mid = low + high/2;
        MergeSortFunction(arr, low, mid);
        MergeSortFunction(arr, mid+1, high);
        Merge(arr,low,mid,high);
    }

    public void Merge(int[] arr, int low, int mid, int high)
    {
        List<int> newArray = new List<int>();
        int left = low;
        int right = mid+1;
        while (left<=mid && right<=high)
        {
            if (arr[left] < arr[right])
            {
                newArray.Add(arr[left]);
                left++;
            }
            else
            {
                newArray.Add(arr[right]);
                right++;
            }
        }
        while (left <= mid)
        {
            newArray.Add(arr[left]);
            left++;
        }
        while (right <= high)
        {
            newArray.Add(arr[right]);
            right++;
        }
        for(int i=low; i <= high; i++)
        {
            arr[i] = newArray[i];
        }
    }
}

