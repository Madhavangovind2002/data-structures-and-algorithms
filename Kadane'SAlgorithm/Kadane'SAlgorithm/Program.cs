using System;
namespace KadaneAlgorithm
{
    class KadaneLagorithm
    {
        public static void Main(string[] args)
        {
            int[] arr = { -2, -3, -7, -2, -10, -4 };
            int result = KadaneAlgorithm(arr);
            Console.WriteLine("The maximum subarray sum is: " + result);
        }

        public static int KadaneAlgorithm(int[] arr)
        {
            int globalMax = int.MinValue;
            int localSum=0;
            for (int i=0;i<arr.Length;i++)
            {
                if (localSum + arr[i]>globalMax)
                {
                    localSum += arr[i];
                    globalMax = localSum;
                }
                else if (localSum + arr[i]<globalMax)
                {
                     localSum += arr[i];
                }
                if (localSum + arr[i] < 0 && localSum + arr[i] < globalMax)
                {
                    localSum = 0;
                }
            }
            return globalMax;

        }
    }
}
