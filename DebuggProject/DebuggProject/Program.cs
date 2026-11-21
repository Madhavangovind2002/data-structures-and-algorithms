public class Solution
{
    public int[] LimitOccurrences(int[] nums, int k)
    {
        Dictionary<int, int> countOfNums = new Dictionary<int, int>();
        List<int> result = new List<int>();
        foreach (var num in nums)
        {
            if (!countOfNums.ContainsKey(num))
            {
                result.Add(num);
                countOfNums.Add(num, 1);
            }
            else if (countOfNums.ContainsKey(num))
            {
                if (countOfNums[num] != k)
                {
                    result.Add(num);
                    countOfNums[num]++;
                }
            }
        }
        return result.ToArray();
    }
    public int PasswordStrength(string password)
    {
        int strenght = 0;
        Dictionary<char, int> charCount = new Dictionary<char, int>();
        foreach (var pass in password)
        {
            if (pass <= 90 && pass >= 65 && !charCount.ContainsKey(pass))
            {
                strenght += 2;
                charCount.Add(pass, 1);
            }
            else if (pass <= 122 && pass >= 97 && !charCount.ContainsKey(pass))
            {
                strenght += 1;
                charCount.Add(pass, 1);
            }
            else if (pass <= 57 && pass >= 48 && !charCount.ContainsKey(pass))
            {
                strenght += 3;
                charCount.Add(pass, 1);
            }
            else if ((pass == 33 || pass == 64 || pass == 35 || pass == 36) && !charCount.ContainsKey(pass))
            {
                strenght += 5;
                charCount.Add(pass, 1);
            }
        }
        return strenght;
    }
    public int[] AddValuesToArrayTow(int[] nums2, int[] queries)
    {
        Dictionary<int, bool> IsVisited= new Dictionary<int, bool>();
        for (int i=1;i<=queries.Length-2;i++)
        {
            if (!IsVisited.ContainsKey(queries[i]))
            {
                nums2[queries[i]] = nums2[queries[i]] + queries[3];
                IsVisited.Add(queries[i], true);
            }
        }
        return nums2;
    }
    public int CalculatePairs(int[] nums1, int[] nums2, int sum)
    {
        int pairs=0;
        for (int i=0;i<nums1.Length;i++)
        {
            for (int j=0;j<nums2.Length;j++)
            {
                if (nums1[i] + nums2[j]==sum)
                {
                    pairs ++;
                }
            }
        }
        return pairs;
    }
    public int[] NumberOfPairs(int[] nums1, int[] nums2, int[][] queries)
    {
        List<int> result = new List<int>();
        for (int i = 0; i < queries.Length;i++)
        {
            if (queries[i][0]==1)
            {
                nums2 = AddValuesToArrayTow(nums2, queries[i]);
            }
            else
            {
                int sum = CalculatePairs(nums1, nums2, queries[i][1]);
                result.Add(sum);
            }
        }
        return result.ToArray();
    }
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        int[] nums = { 1, 2, 3 };
        int k = 2;
        var result = solution.LimitOccurrences(nums, k);
        Console.WriteLine(string.Join(", ", result));
        var password = "cjG!oov!i";
        var result2 = solution.PasswordStrength(password);
        Console.WriteLine(result2);
        int[] nums1 = { 49, 10 };
        int[] nums2 = { 1, 10, 30, 9, 32, 7, 42, 1, 36, 12, 11, 32, 51, 47, 29, 12, 23, 50, 41, 5, 1, 18, 50, 23, 10, 32, 53};
        int[][] queries = [[1, 11, 24, 30], [2, 35], [1, 1, 21, 31], [2, 93], [2, 102]];
        var output = solution.NumberOfPairs(nums1,nums2,queries);
        Console.WriteLine(string.Join(",", output));
    }
}