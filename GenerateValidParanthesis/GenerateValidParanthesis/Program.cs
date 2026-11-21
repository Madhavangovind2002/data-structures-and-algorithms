using System;
public class GenerateValidParanthesis
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the total number of digits");
        int.TryParse(Console.ReadLine(), out int digits);
        List<string> listOfParenthesis = new List<string>();
        GenerateValidParanthesis generateValidParanthesis = new GenerateValidParanthesis();
        generateValidParanthesis.GetListofAllPossibleParanthesis("", listOfParenthesis, digits, 0, 0);
        Console.WriteLine("The list of possible parenthesis are given below");
        Console.WriteLine(string.Join(",", listOfParenthesis));
    }

    public void GetListofAllPossibleParanthesis(string paranthesis, List<string> result, int digits, int openCount, int closeCount)
    {
        if (paranthesis.Length==2*digits)
        {
            result.Add(paranthesis);
            return;
        }
        //In this method we recursively add the parenthesis. At first we add the open brackets in recursion and then add the closed brackets
        //Here we are calculating the open count <close count because it may cause the invalid parenthesis
        if (openCount < digits)
        {
            GetListofAllPossibleParanthesis(paranthesis+"(",result,digits,openCount+1,closeCount);
        }
        if (closeCount < openCount)
        {
            GetListofAllPossibleParanthesis(paranthesis+")", result, digits, openCount, closeCount+1);
        }
    }
}