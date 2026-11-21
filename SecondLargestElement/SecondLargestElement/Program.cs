using System;
public class HelloWorld
{
    public static void Main(string[] args)
    {
        HelloWorld world = new HelloWorld();
        int[] arr = {10,10,10,10,10};
        int max = world.SecondLargestApproach2(arr);
        Console.WriteLine(max);
    }

    public int Second_LargestApproach1(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int largerCount = 0;
            for (int j = 0; j < arr.Length; j++)
            {
                if (arr[i] >= arr[j])
                {
                    largerCount++;
                }
            }
            if (largerCount == arr.Length - 2)
            {
                return arr[i];
            }
        }
        return -1;
    }
    public int SecondLargestApproach2(int[] arr)
    {
        for (int iteration=0;iteration<arr.Length;iteration++)
        {
            int max = 0;
            for (int index=iteration;index<arr.Length;index++)
            {
                if (arr[index] > max)
                {
                    max = arr[index];
                }
            }
            int indexOfCurrentMax = FindPositionOfElement(arr[iteration..arr.Length], max)+ iteration;
            if (indexOfCurrentMax > 0)
            {
                arr[indexOfCurrentMax] = arr[iteration];
                arr[iteration] = max;
            }
            if (iteration > 0)
            {
                if(arr[iteration] < arr[iteration - 1])
                {
                    return arr[iteration];
                }
            }
        }
        return -1;
    }

    public int FindPositionOfElement(int[] arr, int n)
    {
        for (int index=0;index<arr.Length;index++)
        {
            if(arr[index] == n)
            {
                return index;
            }
        }
        return -1;
    }
}