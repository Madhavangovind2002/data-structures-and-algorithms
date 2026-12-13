using System;
using System.Collections.Generic;
using System.Linq;

public class InfinixToPrefixConversion
{
    public static void Main(string[] args)
    {
        string inputExpression = "((a-(b/c))*((a/k)-l))";
        InfinixToPrefixConversion infinixToPrefixConversion = new InfinixToPrefixConversion();
        var result = infinixToPrefixConversion.GetPostfixOfReversedString(inputExpression);
        Console.WriteLine(result);
    }
    public string GetPostfixOfReversedString(string inputString)
    {
        string reversedInputString = new string(inputString.Reverse().ToArray());
        reversedInputString = ReplaceBracesInOppsoiteDirectionOfReversedInputString(reversedInputString);
        string result = "";
        Stack<char> stack = new Stack<char>();
        for (int i = 0; i < reversedInputString.Length; i++)
        {
            if (reversedInputString[i] == '(')
            {
                stack.Push(reversedInputString[i]);
            }
            else if (reversedInputString[i] == '+' || reversedInputString[i] == '-' || reversedInputString[i] == '*' || reversedInputString[i] == '/' || reversedInputString[i] == '%')
            {
                result = CheckPrecedenceAndAppendSign(result, reversedInputString[i], stack);
            }
            else if (reversedInputString[i] == ')')
            {
                Console.WriteLine($"Reachec end braces so removing the operands untill braces{reversedInputString[i]}");
                while (stack.Peek() != '(')
                {
                    result += stack.Pop();
                }
                stack.Pop();
            }
            else
            {
                result += reversedInputString[i];
            }
        }
        while (stack.Count != 0)
        {
            result += stack.Pop();
        }
        var reversedResult = new string(result.Reverse().ToArray());
        return reversedResult;
    }

    public string CheckPrecedenceAndAppendSign(string resultantString, char currentOperand, Stack<char> stack)
    {
        Dictionary<char, int> map = new Dictionary<char, int>
        {
            {'(',0 },
            { ')',0},
            {'+',1 },
            {'-',1 },
            {'*',2 },
            {'%',2 },
            {'/',2 },
            {'^',3 },
        };
        bool check = true;
        while (check)
        {
            if (stack.Count != 0)
            {
                if (map[stack.Peek()] > map[currentOperand])
                {
                    resultantString += stack.Pop();
                }
                else
                {
                    stack.Push(currentOperand);
                    check = false;
                }
            }
            else
            {
                stack.Push(currentOperand);
                check = false;
            }
        }
        return resultantString;
    }
    public string ReplaceBracesInOppsoiteDirectionOfReversedInputString(string reversedInputString)
    {
        char[] charofReversedString = reversedInputString.ToCharArray();
        for (int i = 0; i < charofReversedString.Length; i++)
        {
            if (charofReversedString[i] == '(')
            {
                charofReversedString[i] = ')';
            }
            else if (reversedInputString[i] == ')')
            {
                charofReversedString[i] = '(';
            }
        }
        reversedInputString = new string(charofReversedString);
        return reversedInputString;
    }
}