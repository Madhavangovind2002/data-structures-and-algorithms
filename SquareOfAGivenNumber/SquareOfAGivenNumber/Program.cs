using System;
namespace SquareRootOfAGivenNumber;
class SquareRootOfAGivenNumber
{
    public static void Main(string[] args)
    {
        int num = 28;
        int num2 = 27;
        int rootLevel = 4;
        int result = GetSquareRootOfTheNumberByusingBinarySearch(num);
        int result2 = GetNRootOfNumberByUsingBinarySearch(num2, rootLevel);
        Console.WriteLine(result);
        Console.WriteLine(result2);
    }

    public static int GetSquareRootOfTheNumberByusingBinarySearch(int num)
    {
        int result = -1;
        int left = 0;
        int right = num / 2;
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (mid * mid <=num)
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }
        return result;
    }

    public static int GetNRootOfNumberByUsingBinarySearch(int num, int n)
    {
        int result = -1;
        int left=1;
        int right=num / 2;
        while (left<=right)
        {
            int mid = (left + right) / 2;
            if (Math.Pow(mid, n) == num)
            {
                return mid;
            }
            if(Math.Pow(mid, n) > n)
            {
                right = mid-1;
            }
            else 
            {
                left = mid + 1;
            }
        }
        return result;
    }
}