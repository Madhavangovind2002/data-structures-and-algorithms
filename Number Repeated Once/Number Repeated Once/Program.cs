using System;
namespace Number_Repeated_Once
{
    class NumberRepeatedOnce
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5,6,5,4,2,3,3,6,4};
            int result = new NumberRepeatedOnce().FindSingleOccurenceNumber(numbers);
            Console.WriteLine("The number that occurs only once is: " + result);
        }
        public int FindSingleOccurenceNumber(int[] num)
        {
            int currentOccuredNumber = int.MaxValue;
            for (int i = 0; i < num.Length; i++)
            {
                if (currentOccuredNumber == num[i])
                {
                    continue;
                }
                for (int j = 0; j < num.Length; j++)
                {
                    if (num[i] == num[j] && i!=j)
                    {
                        currentOccuredNumber = num[i];
                        break;
                    }
                }
                if (currentOccuredNumber != num[i])
                {
                    return num[i];
                }
            }
            return currentOccuredNumber;
        }
    }
}