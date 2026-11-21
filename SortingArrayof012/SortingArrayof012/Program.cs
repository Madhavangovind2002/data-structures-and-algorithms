using System;
namespace SortArray012;
public class SortArrayOfZeroOneAndTwo 
{
    public static void Main(string[] args)
    {
        int[] arr = { 0, 1, 2, 0, 1, 2, 1, 0 };
        int[] array = { 0, 1, 2, 0, 1, 2, 1, 0 };
        Dictionary<int, int> CountMap = new Dictionary<int, int>
        {
            { 0,0},
            { 1,0},
            { 2,0}
        };
        for(int i = 0; i < arr.Length; i++)
        {
            CountMap[arr[i]]++;
        }

        int arrayIndex = 0;
        foreach (var keys in CountMap.Keys)
        {
            int count = CountMap[keys];
            for(int j = 0; j < count; j++)
            {
                arr[arrayIndex]=keys;
                arrayIndex++;
            }
        }
        Console.WriteLine(string.Join(",", arr));
        DutchNationalFlagAlgorithm(array);
        Console.WriteLine(string.Join(",",array));
    }

    public static void DutchNationalFlagAlgorithm(int[]array)
    {
        int low = 0;
        int mid = 0;
        int high = array.Length - 1;
        while(low<=mid && mid<high && high >= mid)
        {
            if (array[mid]==0)
            {
                int temp = array[mid];
                array[mid]=array[low];
                array[low]=temp;
                low++;
                mid++;
            }
            else if (array[mid]==1)
            {
                mid++;
            }
            else if (array[mid] == 2)
            {
                int temp = array[mid];
                array[mid]=array[high];
                array[high]=temp;
                high--;
            }
        }
    }
}

