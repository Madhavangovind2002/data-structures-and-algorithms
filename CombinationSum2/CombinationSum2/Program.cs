using System.Formats.Tar;

public class CombinationSum2
{
    public static void Main(string[] args)
    {
        int[] array = { 2,1,2,2,5};
        Array.Sort<int>(array);
        int target = 5;
        List<List<int>> listOfUniqueCombination = new List<List<int>>();
        List<int> currentUniqueCombination = new List<int>();
        CombinationSum2 combinationSum2 = new CombinationSum2();
        combinationSum2.GetListOfAllPossibleCombination(array, listOfUniqueCombination, currentUniqueCombination, target, 0,0);
        foreach (var combination in listOfUniqueCombination)
        {
            Console.WriteLine(string.Join(",", combination));
        }
    }

    public void GetListOfAllPossibleCombination(int[] array, List<List<int>> listOfUniqueCombination, List<int> currentUniqueCombination, int target, int index, int iteration)
    {
        if (index==array.Length)
        {
            if (target == 0)
            {
                listOfUniqueCombination.Add(new List<int>(currentUniqueCombination));
            }
            return;
        }
        if (array[index] <= target)
        {
            if (iteration > 0 && array[index] == array[index - 1])
            {
                index++;
                GetListOfAllPossibleCombination(array, listOfUniqueCombination, currentUniqueCombination, target, index, iteration);
            }
            else
            {
                currentUniqueCombination.Add(array[index]);
                GetListOfAllPossibleCombination(array, listOfUniqueCombination, currentUniqueCombination, target - array[index], index + 1, iteration);
                currentUniqueCombination.RemoveAt(currentUniqueCombination.Count - 1);
            }
            if (currentUniqueCombination.Count == 0)
            {
                iteration++;
            }
        }
        GetListOfAllPossibleCombination(array, listOfUniqueCombination, currentUniqueCombination, target, index + 1, iteration);
    }
}