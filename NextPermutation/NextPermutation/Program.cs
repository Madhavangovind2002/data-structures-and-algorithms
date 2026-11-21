using System;
namespace ListOfPossiblePalindromicSubstring
{
    class Program
    {
        public static void Main(string[] args)
        {
            string s = "abcba";
            var result = PossibleSubstring(s);
            Console.WriteLine("Lsit of Possible Substring");
            foreach(var substring in result)
            {
                Console.WriteLine(string.Join(",", substring));
            }
        }
        public static List<List<string>> PossibleSubstring(string inputString)
        {
            List<List<string>> result = new List<List<string>>();
            List<string> currentList = new List<string>();
            BackTrackingOfString(0, currentList, result, inputString);
            return result;
        }
        public static void BackTrackingOfString(int index, List<string> currentList, List<List<string>> result, string inputString)
        {
            if (index==inputString.Length)
            {
                result.Add(new List<string>(currentList));
                return;
            }

            string temp="";
            for (int i=index;i<inputString.Length;i++)
            {
                temp=temp+inputString[i];
                if (IsPalindrome(temp))
                {
                    currentList.Add(temp);
                    BackTrackingOfString(i + 1, currentList, result, inputString);
                    currentList.RemoveAt(currentList.Count - 1);
                }
            }
        }

        public static bool IsPalindrome(string formedString)
        {
            int startIndex = 0;
            int endIndex = formedString.Length - 1;
            bool isPalindrome = false;
            while (startIndex<endIndex)
            {
                if (formedString[startIndex] == formedString[endIndex])
                {
                    startIndex++;
                    endIndex--;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
    }
}