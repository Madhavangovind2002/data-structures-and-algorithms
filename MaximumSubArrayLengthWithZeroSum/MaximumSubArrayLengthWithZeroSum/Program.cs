using System;
namespace MaximumSubArrayLengthWithZeroSum;
public class MaximumSubArrayLenghtWithZeroSum 
{
    public static void Main(string[] args)
    {
        int[] nums = { 6, -2, 2, -8, 1, 7, 4, -10 };
        int maxLength=0;
        Dictionary<int, int> map = new Dictionary<int, int>();
        int sum = 0;
        for(int i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
            if (nums[i]==0)
            {
                maxLength = i + 1;
            }
            else
            {
                if (map.ContainsKey(sum))
                {
                    maxLength = Math.Max(maxLength, i - map[sum]);
                }
                else
                {
                    map.Add(sum, maxLength);
                }
            }
        }
        Console.WriteLine("Maximum length of subarray with sum 0 is: " + maxLength);
    }
}
