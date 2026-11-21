public class SumOfSubset2
{
    public static void Main(string[] args)
    {
        int[] arr = { 1, 2, 2 };
        List<int> currentCombination = new List<int>();
        List<List<int>> result = new List<List<int>>();
        SumOfSubset2 sum = new SumOfSubset2();
        sum.GetListOfPossibleUniqueSubset(arr, result, currentCombination, 0);
        foreach (var combination in result)
        {
            Console.WriteLine(string.Join(",", combination));
        }
    }

    public void GetListOfPossibleUniqueSubset(int[]arr, List<List<int>> result, List<int> currentCombination, int index)
    {
        if (index==arr.Length)
        {
            return;
        }

        for (int i=index; i<arr.Length;i++)
        {
            if (i > index && arr[i] == arr[i - 1]) continue;

            currentCombination.Add(arr[i]);
            result.Add(new List<int>(currentCombination));
            GetListOfPossibleUniqueSubset(arr, result, currentCombination, i+1);

            currentCombination.RemoveAt(currentCombination.Count-1);

        }
    }
}