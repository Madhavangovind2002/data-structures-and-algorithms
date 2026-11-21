using System.Security;
using System.Security.Cryptography.X509Certificates;

public class ListOfPossibleSubSequence
{
    public static void Main(string[] args)
    {
        string s = "abc";
        List<string> listOfSubSequence = new List<string>();
        ListOfPossibleSubSequence listOfPossibleSubSequence = new ListOfPossibleSubSequence();
        listOfPossibleSubSequence.getListofPossibleSubSequence(s,0,listOfSubSequence,"");
        Console.WriteLine("The total Number of sub sequence in the string is gien below");
        Console.WriteLine(string.Join(",", listOfSubSequence));
    }

    public void getListofPossibleSubSequence(string s, int index, List<string> listOfPossibleSequence, string currentSequence)
    {
        if (index == s.Length)
        {
            return;
        }

        currentSequence = currentSequence + s[index];
        listOfPossibleSequence.Add(currentSequence);
        getListofPossibleSubSequence(s,index+1,listOfPossibleSequence, currentSequence);
        currentSequence = currentSequence.Substring(0, index);
        getListofPossibleSubSequence(s, index+1, listOfPossibleSequence, currentSequence);
    }
}