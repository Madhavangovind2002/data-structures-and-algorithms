using System;
namespace QuickSort;

public class QuickSort
{
    static void Main(string[] args)
    {
        QuickSort quickSort = new QuickSort();
        int[] arrayToSort = { 5, 7, 2, 9, 4, 8, 6 };
        Console.WriteLine("Before Sortin" + string.Join(" ", arrayToSort));
        quickSort.QuickSortMethod(arrayToSort,0,arrayToSort.Length-1);
        Console.WriteLine("After Sorting"+ string.Join(" ", arrayToSort));
    }

    public void QuickSortMethod(int[] arr, int low, int high)
    {
        if (low < high)
        {
            int pivot = ArrayPartionerFunction(arr, low, high);
            QuickSortMethod(arr,low, pivot-1);
            QuickSortMethod(arr, pivot + 1, high);
        }
    }

    public int ArrayPartionerFunction(int[]arr, int low, int high)
    {
        int pivot = arr[low];
        int i = low;
        int j = high;

        while (i<j)
        {
            while (arr[i]<=pivot && i<=high-1)
            {
                i++;
            }
            while (arr[j]>pivot && j>=low+1)
            {
                j--;
            }
            if (i < j)
            {
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j]=temp;
            }
        }
        arr[low] = arr[j];
        arr[j] = pivot;
        return j;
    }
}
