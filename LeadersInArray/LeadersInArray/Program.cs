using System;
namespace LeadersInArray;
public class LeadersInArray
{
    public static void Main(string[] args)
    {
        int[] arr = { 4, 7, 1, 0 };
        Console.WriteLine("Leaders in the array are:");
        FindLeaders(arr);
    }
    public static void FindLeaders(int[] arr)
    {
        int i= 0;
        int j = 0;
        while (i<arr.Length-1)
        {
            while (j<arr.Length)
            {
                if (arr[i]<arr[j])
                {
                    break;
                }
                j++;
            }
            if (j==arr.Length)
            {
                Console.WriteLine(arr[i]);
                i++;
                j = i+1;
            }
            i++;
            j= i+1;
        }
        Console.WriteLine(arr[arr.Length-1]);
    }
}