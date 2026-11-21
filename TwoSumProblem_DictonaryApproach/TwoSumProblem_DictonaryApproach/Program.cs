using System;
using System.Collections.Generic;
namespace TwoSumProblem_DictonaryApproach;
public class TwoSumProblemDictonaryApproacj
{
    public static void Main(string[] args)
    {
        int[] array = { 2, 6, 5, 8, 11 };
        int target = 14;
        int[] result = TwoSum(array, target);
        if(result.Length>0)
            Console.WriteLine("Yes");
        else
            Console.WriteLine("No");
    }
    public static int[] TwoSum(int[] array, int target)
    {
        List<int> result = new List<int>();
        Dictionary<int, int> numDict = new Dictionary<int, int>();
        for (int index=0;index<array.Length-1;index++)
        {
            if (numDict.ContainsValue(target-array[index]))
            {
                result.Add(numDict.FirstOrDefault(x => x.Value == target - array[index]).Key);
                result.Add(index);
                return result.ToArray();
            }
            if (!numDict.ContainsKey(index))
            {
                numDict.Add(index, array[index]);
            }
        }
        return result.ToArray();
    }
}