using System.Diagnostics.CodeAnalysis;

public class SumOfSubset
{
    public static void Main(string[] args)
    {
        int[] arr = { 5, 2, 1 };
        List<int> result = new List<int>();
        SumOfSubset sumOfSubset = new SumOfSubset();
        int currentSum = 0;
        sumOfSubset.FindListOfPossibleSubsetSum(arr,result,0, currentSum);
        result.Sort();
        Console.WriteLine(string.Join(",", result));
    }

    public void FindListOfPossibleSubsetSum(int[] arr,List<int>result, int index, int currentSum)
    {
        if (index==arr.Length)
        {
            result.Add(currentSum);
            return;
        }

        FindListOfPossibleSubsetSum(arr, result, index + 1, currentSum + arr[index]);
        FindListOfPossibleSubsetSum(arr, result, index + 1, currentSum);
    }
}