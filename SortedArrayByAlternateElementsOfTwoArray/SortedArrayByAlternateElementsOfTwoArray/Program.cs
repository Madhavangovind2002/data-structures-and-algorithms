using System;
namespace SortedArrayByAlternateElementsOfTwoArray;
public class SortedArrayFromTwoArrays 
{
    public static void Main(string[]args)
    {
        int[] array1 = { 10, 15, 25 };
        int[] array2 = { 1, 5, 20, 30 };
        var result = ResultOfArray(array1, array2);
        foreach(var list in result)
        {
            Console.WriteLine(string.Join(", ", list));
        }
    }

    public static List<List<int>> ResultOfArray(int[] array1, int[] array2)
    {
        List<List<int>> listofPossibleSortedArray= new List<List<int>>();
        List<int> currentPossibleArray = new List<int>();
        GenerateListOfPossibleArray(listofPossibleSortedArray,currentPossibleArray,array1, array2, 0,0);
        return listofPossibleSortedArray;
    }
    public static void GenerateListOfPossibleArray(List<List<int>> listofPossibleSortedArray, List<int> currentPossibleArray, int[] array1, int[] array2, int currentFirstIndex, int currentSecondIndex)
    {
        if(currentSecondIndex==array2.Length-1|| currentFirstIndex == array1.Length - 1)
        {
            return;
        }
        while (currentFirstIndex<array1.Length-1 && currentSecondIndex<array2.Length-1)
        {
            if (array1[currentFirstIndex] < array2[currentSecondIndex])
            {
                
                currentFirstIndex++;
            }
            else if (array2[currentSecondIndex] < array1[currentFirstIndex])
            {
                currentSecondIndex++;
            }
            if (array2[currentSecondIndex] > array1[currentFirstIndex])
            {
                currentPossibleArray.Add(array1[currentFirstIndex]);
                currentPossibleArray.Add(array2[currentSecondIndex]);
                listofPossibleSortedArray.Add(new List<int>(currentPossibleArray));
                GenerateListOfPossibleArray(listofPossibleSortedArray, currentPossibleArray, array1, array2, currentFirstIndex, currentSecondIndex);
            }
        }
    }
}
