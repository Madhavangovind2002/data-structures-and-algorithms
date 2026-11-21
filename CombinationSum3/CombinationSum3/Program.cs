public class CombinationSum3 
{
    public static void Main(string[] args)
    {
        int maximumNumberOfElements = 3;
        int number = 7;
        List<int> currentList = new List<int>();
        List<List<int>> listOfPossibleUniqueCombination = new List<List<int>>();
        CombinationSum3 combinationSum3 = new CombinationSum3();
        combinationSum3.FindListOfUniqueCombination(number, 1, currentList, listOfPossibleUniqueCombination);
        foreach (var combination in listOfPossibleUniqueCombination)
        {
            Console.WriteLine(string.Join(",",combination));
        }
    }

    public void FindListOfUniqueCombination(int num, int currentNumber, List<int> currentList, List<List<int>> listOfPossibleUniqueCombination)
    {
        if (currentNumber > 9|| currentList.Count==3)
        {
            if (num==0 && currentList.Count==3)
            {
                listOfPossibleUniqueCombination.Add(new List<int>(currentList));
            }
            return;
        }

        if (currentNumber<=num)
        {
            currentList.Add(currentNumber);
            FindListOfUniqueCombination(num - currentNumber, currentNumber + 1, currentList, listOfPossibleUniqueCombination);
            currentList.Remove(currentNumber);
        }
        FindListOfUniqueCombination(num, currentNumber+1, currentList, listOfPossibleUniqueCombination);
    }
}
