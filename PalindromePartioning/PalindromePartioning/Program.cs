public class PalindromePartioning 
{
    public static void Main(string[] args)
    {
        string s = "aabb";
        List<List<string>> listOfPossiblePalindromicString = new List<List<string>>();
        List<string> currentListOfString = new List<string>(); 
        PalindromePartioning palindrome = new PalindromePartioning();
        palindrome.GetListOfPossiblePalindromicSubstring(listOfPossiblePalindromicString, currentListOfString, 0, s);
        foreach (var palindromeSubstring in listOfPossiblePalindromicString)
        {
            Console.WriteLine(string.Join(",", palindromeSubstring));
        }
    }

    public void GetListOfPossiblePalindromicSubstring(List<List<string>> listOfPossiblePalindromicString, List<string> currentListOfString, int currentLength, string inputString)
    {
        if (currentLength==inputString.Length)
        {
            listOfPossiblePalindromicString.Add(new List<string>(currentListOfString));
            return;
        }
        for (int i = currentLength; i < inputString.Length; i++)
        {
            if (CheckIfStringIsPalindrome(inputString,currentLength,i))
            {
                currentListOfString.Add(inputString.Substring(currentLength,i-currentLength+1));
                GetListOfPossiblePalindromicSubstring(listOfPossiblePalindromicString, currentListOfString, i + 1, inputString);
                currentListOfString.RemoveAt(currentListOfString.Count-1);
            }
        }
    }

    public bool CheckIfStringIsPalindrome(string inputString, int startIndex, int endIndex)
    {
        while (startIndex<=endIndex)
        {
            if (inputString[startIndex] != inputString[endIndex])
            {
                return false;
            }
            startIndex++;
            endIndex--;
        }
        return true; 
    }
}
