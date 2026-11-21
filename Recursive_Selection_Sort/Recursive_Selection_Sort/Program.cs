using System;
namespace RecursiveSelectionSort;

public class RecursiveSelectionSort
{
    static void Main(string[] args)
    {
        RecursiveSelectionSort obj = new RecursiveSelectionSort();
        int[] arrayToSort= { 64, 25, 12, 22, 11 };
        Console.WriteLine("Original array: " + string.Join(", ", arrayToSort));
        obj.RecursiveSelectionSortMethod(arrayToSort, 0);
        Console.WriteLine("Array after sorting"+string.Join(",", arrayToSort));
    }

    public void RecursiveSelectionSortMethod(int[]arr, int currentIteration)
    {
        if(currentIteration == arr.Length)
        {
            return;
        }
        int minIndex = currentIteration;
        while (minIndex>0)
        {
            if (arr[minIndex-1]>arr[minIndex])
            {
                int temp = arr[minIndex];
                arr[minIndex] = arr[minIndex - 1];
                arr[minIndex-1] = temp;
                minIndex--;
            }
            else
            {
                minIndex--;
            }
        }
        RecursiveSelectionSortMethod(arr, currentIteration + 1);
    }
}