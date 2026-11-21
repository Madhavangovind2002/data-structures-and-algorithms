using System;
namespace ThreeSumProblem;
public class ThreeSumProblemUsing3Pointer
{
    public static void Main()
    {
        int[] nums = { 1000000000, 1000000000, 1000000000, 1000000000 };
        var result=GetAllPossibleTriplets(nums);
        foreach(var list in result)
        {
            Console.WriteLine(string.Join(", ", list));
        }
    }
    public static IList<IList<int>> GetAllPossibleTriplets(int[] nums)//Ai Generated. Since you are using the 3 pointers you no need to calculate unitll the last and to avoid duplicates you should check for the next ones like checking in the pointer1, 2 and 3.
    {
        IList<IList<int>> listOfTriplets = new List<IList<int>>();
        Array.Sort(nums); // O(n log n)

        for (int pointer1 = 0; pointer1 < nums.Length - 2; pointer1++)
        {
            // Skip duplicates for pointer1
            if (pointer1 > 0 && nums[pointer1] == nums[pointer1 - 1])
                continue;

            int pointer2 = pointer1 + 1;
            int pointer3 = nums.Length - 1;

            while (pointer2 < pointer3)
            {
                int sum = nums[pointer1] + nums[pointer2] + nums[pointer3];

                if (sum == 0)
                {
                    listOfTriplets.Add(new List<int> { nums[pointer1], nums[pointer2], nums[pointer3] });

                    // Skip duplicates
                    while (pointer2 < pointer3 && nums[pointer2] == nums[pointer2 + 1]) pointer2++;
                    while (pointer2 < pointer3 && nums[pointer3] == nums[pointer3 - 1]) pointer3--;

                    pointer2++;
                    pointer3--;
                }
                else if (sum < 0)
                {
                    pointer2++;
                }
                else
                {
                    pointer3--;
                }
            }
        }
        return listOfTriplets;
    }
}
