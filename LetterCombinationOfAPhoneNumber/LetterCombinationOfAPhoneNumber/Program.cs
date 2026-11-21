public class LetterCombinationOfPhoneNumber 
{
    public static void Main(string[] args)
    {
        string input = "3";
        Dictionary<char, string> numberToLetterCombination = new Dictionary<char, string>
        {
            {'2', "abc" },
            {'3',"def" },
            {'4', "ghi" },
            {'5',"jkl" },
            {'6',"mno" },
            {'7',"pqrs" },
            {'8',"tuv" },
            {'9',"wxyz" }
        };
        IList<IList<string>> listOfPossibleNumbers = new List<IList<string>>();
        IList<string> currentList = new List<string>();
        LetterCombinationOfPhoneNumber letterCombinationOfPhoneNumber = new LetterCombinationOfPhoneNumber();
        letterCombinationOfPhoneNumber.GetListOfPossibleCombinationOfMobileNumber(0,currentList,input, numberToLetterCombination,"");
        Console.WriteLine(string.Join(",", currentList));
    }

    public void GetListOfPossibleCombinationOfMobileNumber(int index, IList<string> listOfPossibleString, string input, Dictionary<char, string> numberToLetterCombination, string currentString)
    {
        if (index==input.Length)
        {
            listOfPossibleString.Add(currentString);
            return;
        }
        numberToLetterCombination.TryGetValue(input[index], out string value);
        for (int i=0;i<value.Length;i++)
        {
            GetListOfPossibleCombinationOfMobileNumber(index + 1, listOfPossibleString, input, numberToLetterCombination, currentString + value[i]);
        }
    }
}
