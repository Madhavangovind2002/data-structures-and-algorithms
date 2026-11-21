using System;

public class RemoveDuplicateInSortedArray
{
    public static void Main()
    {
        int[] array = { 1, 1, 2, 2, 3, 3, 4, 4, 4, 5, 5, 6, 6, 6 };
        var result = new RemoveDuplicateInSortedArray().GetArraywithDUplictesAtLast(array);
        Console.WriteLine(string.Join(", ", result.Item1));
    }

    public (int[], int) GetArraywithDUplictesAtLast(int[] array)
    {
        int startElement= array[0];
        int index=1;
        for (int i=0;i<array.Length-1;i++)
        {
            if (array[i] > startElement)
            {
                array[index] = array[i];
                startElement = array[i];
                index++;
            }
        }
        return (array, index);
    }
}