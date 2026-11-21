public class BinaryValuesWithNoConsecutive1
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of digits");
        int.TryParse(Console.ReadLine(), out int digit);
        BinaryValuesWithNoConsecutive1 binaryValuesWithNoConsecutive1 = new BinaryValuesWithNoConsecutive1();
        var result = binaryValuesWithNoConsecutive1.GetListOfPossibleBinaryString(digit);
        Console.WriteLine(string.Join(",", result));
    }

    public List<string> GetListOfPossibleBinaryString(int digit)
    {
        List<string> result = new List<string>();
        GetBinarDigit(digit,"",0,result);
        return result;
    }

    public void GetBinarDigit(int digit, string currentString, int iteration, List<string> result)
    {
        char[] binary = { '0', '1' };
        if (iteration == digit)
        {
            result.Add(currentString);
            return;
        }
        foreach (char character in binary)
        {
            if (string.IsNullOrEmpty(currentString))
            {
                currentString += character;
                iteration++;
                GetBinarDigit(digit, currentString, iteration, result);
            }
            else if (currentString[iteration-1]=='1' && character!='1')
            {
                currentString += character;
                iteration++;
                GetBinarDigit(digit, currentString, iteration, result);
            }
            else if(currentString[iteration - 1] != '1')
            {
                currentString += character;
                iteration++;
                GetBinarDigit(digit, currentString, iteration, result);
            }
            currentString = currentString.Substring(0,iteration-1);
            iteration--;
        }
    }
}