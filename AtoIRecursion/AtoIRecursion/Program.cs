using System;
namespace AtoIRecursion;
public class AtoIRecursion
{
    public static void Main(string[] args)
    {
        string input = Console.ReadLine();
        AtoIRecursion atoIRecursion = new AtoIRecursion();
        bool isNegativelySigned = input.Contains("-");
        bool isPostivelySigned = input.Contains("+");
        int index = 0;
        while (index < input.Length)
        {
            if (input[index]==' ')
            {
                index++;
            }
            else
            {
                break;
            }
        }
        if (input[index] == '-' || input[index]=='+')
        {
            index++;
        }
        int result = atoIRecursion.ConvertToString(input, 0, index);
        if (isNegativelySigned)
        {
            result = result * -1;
        }
        Console.WriteLine($"The result of string to int Conversion {result}");
    }

    public int ConvertToString(string s, int num, int index)
    {
        if (index>=s.Length || !char.IsDigit(s[index]))
        {
             return num;
        }
        if (char.IsDigit(s[index]))
        {
            num = num * 10 + (int)s[index] - '0';
        }
        return ConvertToString(s, num, index + 1);
    }
}