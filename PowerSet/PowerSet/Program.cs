using System;
using System.Dynamic;
public class PowerSet
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the string to find out the list of Power Set");
        string s= Console.ReadLine();
        List<string> listOfPossibleString = new List<string>();
        PowerSet powerset = new PowerSet();
        powerset.GetListOfPossibleStrings(listOfPossibleString, "" + s[0],0,1,1,s);
        Console.WriteLine(string.Join(",", listOfPossibleString));
    }

    public void GetListOfPossibleStrings(List<string> listOfPossibleString, string currentPermutated, int start, int end, int iterativeEnd, string input)
    {
        if(!string.IsNullOrEmpty(currentPermutated)) 
            listOfPossibleString.Add(currentPermutated);

        if (end>input.Length-1)
        {
            iterativeEnd++;
            end=iterativeEnd;
            currentPermutated = input.Substring(start,1);
        }
        if (iterativeEnd==input.Length && end>input.Length-1)
        {
            start++;
            end = start + 1;
            iterativeEnd = end;
            currentPermutated = input.Substring(start, 1);
            listOfPossibleString.Add(currentPermutated);
        }
        if (end<=input.Length-1)
        {
            GetListOfPossibleStrings(listOfPossibleString, currentPermutated + input[end], start,end+1,iterativeEnd, input);
        }
    }
}