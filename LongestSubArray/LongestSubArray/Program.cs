using System;
namespace LongestSubArray;
public class LongestSubArray
{
    public static void Main(string[] args)
    {
        int sum = 5;
        int[] array = {2,3,5};
        List<List<int>> list = new List<List<int>>();
        int startIndex = 0;
        int endIndex=startIndex+1;
        int currentSum = 0;
        List<int> subList = new List<int>();
        subList.Add(array[startIndex]);
        currentSum+= array[startIndex];
        while (startIndex < array.Length - 1 && endIndex <= array.Length - 1)
        {
            if (currentSum + array[endIndex] < sum)
            {
                currentSum += array[endIndex];
                subList.Add(array[endIndex]);
                endIndex++;
            }
            else if (currentSum + array[endIndex] == sum)
            {
                subList.Add(array[endIndex]);
                if (subList.Count > 1)
                {
                    list.Add(new List<int>(subList));
                }
                subList.Clear();
                startIndex++;
                endIndex = startIndex + 1;
                currentSum = array[startIndex];
                subList.Add(array[startIndex]);
            }
            else if (currentSum + array[endIndex] > sum)
            {
                subList.Clear();
                startIndex++;
                endIndex = startIndex + 1;
                currentSum = array[startIndex];
                subList.Add(array[startIndex]);
            }
        }
        var maxList= list.MaxBy(x=>x.Count);
        Console.WriteLine(string.Join(", ", maxList));
    }
}