using System;
using System.Collections.Generic;
namespace MajorityElementNBy2
{
    public class  MajorityNBY2
    {
        public static void Main(string[] args)
        {
            int[] nums = { 7, 0, 0, 1, 7, 7, 2, 7, 7 };
            int majorityElement = MajorityElement(nums);
            Console.WriteLine("Majority Element is: " + majorityElement);
        }

        public static int MajorityElement(int[] nums)
        {
            int majorityElement=0;
            Dictionary<int, int> counts = new Dictionary<int, int>();
            for(int index = 0; index < nums.Length; index++)
            {
                if (counts.TryGetValue(nums[index], out var value))
                {
                    counts[nums[index]] = value + 1;
                }
                else
                {
                    counts[nums[index]] = 1;
                }
            }
            var majorityPair = counts.OrderByDescending(Kv => Kv.Value).First();
            if (majorityPair.Value > nums.Length / 2)
            {
               majorityElement = majorityPair.Key;
            }
            foreach (var count in counts)
            {
                Console.Write(count);
            }
            return majorityElement;
        }
    }
}