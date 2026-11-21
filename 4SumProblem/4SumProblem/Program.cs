using System;
namespace FourSumProblem;
public class FourSumProblem 
{
    public static void Main(string[] args)
    {
        int[] nums = { 2, 2, 2, 2, 2 };
        int target = 8;
        var result=GenerateAllPossibleQuadruplets(nums, target);
        foreach(var list in result)
        {
            Console.WriteLine(string.Join(",",list));
        }
    }

    public static IList<IList<int>> GenerateAllPossibleQuadruplets(int[] nums, int target)
    {
        IList<IList<int>> possibleQuadruplets = new List<IList<int>>();
        Array.Sort(nums);
        for (int i=0;i<nums.Length-3;i++)
        {
            if (i > 0  && nums[i] == nums[i - 1]) continue;
            for (int j = i+1; j < nums.Length - 2; j++)
            {
                if (j>i+1 && nums[j]==nums[j-1]) continue;
                int k=j+1;
                int l=nums.Length-1;
                while (k < l)
                {
                    long sum = (long)nums[i] + (long)nums[j] + (long)nums[k] + (long)nums[l];
                    if (sum == target)
                    {
                        possibleQuadruplets.Add(new List<int> { nums[i], nums[j], nums[k], nums[l] });
                        while (k < l && nums[k] == nums[k + 1]) k++;
                        while (k < l && nums[l] == nums[l - 1]) l--;
                        k++;
                        l--;
                    }
                    else if (sum < target)
                    {
                        k++;
                    }
                    else
                    {
                        l--;
                    }
                }
            }
        }
        return possibleQuadruplets;
    }
}
