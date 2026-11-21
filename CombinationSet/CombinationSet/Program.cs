public class CombinationSet
{
    public static void Main(string[] args)
    {
        Console.WriteLine("The array that is used as the Input is given below");
        int[] array = { 2,3,6,7 };
        List<List<int>> arrayOfPossibleCombination = new List<List<int>>();
        Console.WriteLine("Enter the target value to find the sum of the values");
        int.TryParse(Console.ReadLine(), out int target);
        CombinationSet combinationSet = new CombinationSet();
        List<int> currentCombination = new List<int>();
        combinationSet.GetListOfPossiblePermutation(arrayOfPossibleCombination, target, array, currentCombination,0);
        foreach (var list in arrayOfPossibleCombination)
        {
            Console.WriteLine(string.Join(",", list));
        }
    }

    public void GetListOfPossiblePermutation(List<List<int>> result, int target, int[] array, List<int> currentCombination, int index)
    {
        if (index == array.Length)
        {
            if (target==0)
            {
                result.Add(new List<int>(currentCombination));
            }
            return;
        }
        if (array[index]<=target)
        {
            currentCombination.Add(array[index]);
            GetListOfPossiblePermutation(result, target - array[index],array,currentCombination, index);
            currentCombination.Remove(array[index]);
        }
        GetListOfPossiblePermutation(result, target, array, currentCombination, index+1);
    }
}