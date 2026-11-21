using System;
namespace PowerInRecursion;
public class PowerInRecursion
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number in double to calculate the Power");
        double.TryParse(Console.ReadLine(), out double number);
        Console.WriteLine("Enter the Power to be raised for the number");
        int.TryParse(Console.ReadLine(), out int power);
        PowerInRecursion powerInRecursion = new PowerInRecursion();
        bool isSigned = int.IsNegative(power);
        if (isSigned)
        {
            power = power * -1;
        }
        if (power == int.MinValue && number == 1)
        {
            return ;
        }
        if (power == int.MinValue && number == -1)
        {
            return ;
        }
        //var result = powerInRecursion.FindPower(power, 0, number, 1.000);
        var result2 = powerInRecursion.FindPowerUsingOddAndEvenApproach(power, number);
        if (isSigned)
        {
            result2 = 1 / result2;
        }
        Console.WriteLine($"The Power of a particular number is {result2}");
        Console.WriteLine($"The Power of a particular number is {result2}");
    }
    public double FindPower(int power, int iteration, double num, double result)
    {
        if (power == iteration)
        {
            return result;
        }
        result = (double)result * num;
        return FindPower(power, iteration + 1, num, result);
    }

    public double FindPowerUsingOddAndEvenApproach(int power, double num)
    {
        if (power == 1|| power==0)
        {
            return num;
        }
        if (power % 2 == 0)
            return FindPowerUsingOddAndEvenApproach(power / 2, num * num);
        else
            return num * FindPowerUsingOddAndEvenApproach(power - 1, num);
    }
}
