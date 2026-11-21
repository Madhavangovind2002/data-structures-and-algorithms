using System;
namespace RecursiveBubbleSort;
class RecursiveBubbleSort
{
    static void Main(string[] args)
    {
        int[] arr = { 13,46,24,52,20,9 };
        int arrayLenght = arr.Length;
        RecursiveBubbleSort rbs = new RecursiveBubbleSort();
        rbs.BubbleSort(arr, arrayLenght);
        foreach (int value in arr)
        {
            Console.WriteLine(value);
        }
    }

    public void BubbleSort(int[] arr, int arrayLenght)
    {
        if (arrayLenght == 1)return;
        for (int currentIndex = 0; currentIndex <=arr.Length-2; currentIndex++)
        {
            if (arr[currentIndex] > arr[currentIndex+1])
            {
                int temp = arr[currentIndex];
                arr[currentIndex] = arr[currentIndex+1];
                arr[currentIndex+1] = temp;
            }
        }
        arrayLenght--;
        BubbleSort(arr, arrayLenght);
    }
}