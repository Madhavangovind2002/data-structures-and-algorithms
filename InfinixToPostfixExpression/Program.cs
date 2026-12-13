using System;
using System.Collections.Generic;

public class InfinixtoPostFixExpression
{
    public static void Main(string[] args)
    {
        string input = "(a+b)*c";
        InfinixtoPostFixExpression infinixtoPostFixExpression = new InfinixtoPostFixExpression();
        var result = infinixtoPostFixExpression.GetPostFixEpression(input);
        Console.WriteLine(result);
    }

    public string GetPostFixEpression(string inputString)
    {
        string outputString = "";
        Stack<char> stack = new Stack<char>();
        for (int i = 0; i < inputString.Length; i++)
        {
            if (inputString[i] == '(')
            {
                Console.WriteLine(inputString[i]);
                stack.Push(inputString[i]);
            }
            else if (inputString[i] == '+' || inputString[i] == '-' || inputString[i] == '*' || inputString[i] == '/' || inputString[i] == '%' || inputString[i] == '^')
            {
                outputString = CheckPrecedenceAndAppendOperatorToString(inputString[i], stack, outputString);
            }
            else if (inputString[i] == ')')
            {
                Console.WriteLine("WhileLopp if brackets are available");
                Console.WriteLine(stack.Peek());
                while (stack.Peek() != '(')
                {
                    Console.WriteLine("Popping out till closed bracket");
                    Console.WriteLine(stack.Peek());
                    outputString += stack.Pop();
                }
                stack.Pop();
            }
            else
            {
                outputString += inputString[i];
            }
        }
        while (stack.Count != 0)
        {
            Console.WriteLine("Popping out till end");
            Console.WriteLine(stack.Peek());
            outputString += stack.Pop();
        }
        return outputString;
    }

    public string CheckPrecedenceAndAppendOperatorToString(char currentOperator, Stack<char> stack, string outputString)
    {
        Dictionary<char, int> orderPrecedence = new Dictionary<char, int>
        {
            {'(',   0},
            {')',   0},
            { '+', 1 },
            { '-', 1 },
            { '*', 2 },
            { '/', 2 },
            { '%', 2 },
            { '^', 3 }
        };
        if (stack.Count != 0)
        {
            if (orderPrecedence[stack.Peek()] > orderPrecedence[currentOperator])
            {
                while (stack.Count != 0 && orderPrecedence[stack.Peek()] >= orderPrecedence[currentOperator])
                {
                    Console.WriteLine("Pushing the operator ton the stack");
                    outputString += stack.Peek();
                    stack.Pop();
                }
                stack.Push(currentOperator);
            }
            else
            {
                stack.Push(currentOperator);
            }
        }
        else
        {
            Console.WriteLine("Pushing the operator in to the Empty stack");
            Console.WriteLine(currentOperator);
            stack.Push(currentOperator);
        }
        return outputString;
    }
}