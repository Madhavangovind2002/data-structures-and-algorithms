using System;
namespace AlternateNegativePositive
{
    class AlternateNegativePositive
    {
        public static void Main(string[] args)
        {
            int[] arr = { 28, -41, 22, -8, -37, 46, 35, -9, 18, -6, 19, -26, -37, -10, -9, 15, 14, 31 };
            int[] resultArrray = new int[arr.Length];
            int startindex= 0;
            int PostiveIndex = 0;
            int NegativeIndex = 1;
            while (startindex<=arr.Length-1)
            {
                if (arr[startindex] > 0)
                {
                    resultArrray[PostiveIndex]=arr[startindex];
                    PostiveIndex += 2;
                    startindex++;
                }
                else if (arr[startindex] <0)
                {
                    resultArrray[NegativeIndex]=arr[startindex];
                    NegativeIndex += 2;
                    startindex++;
                }
                else
                {
                    startindex++;
                }
            }
            arr = resultArrray;
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}