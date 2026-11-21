using System;
namespace PascalTriangle;
public class PascalTriangle 
{
    public static void Main(string[] args) 
    {
        int n = 7;
        List<int> list = new List<int>();
        for(int i = 0; i < n; i++)
        {
            for(int j = 0; j <= i; j++)
            {
                if (j == 0 || j % i == 0)//Since the first and last is always 1 printing 1
                {
                    Console.Write("1 ");
                    list.Add(1);//Storing them in the list to calsulate the sum of the diagonal
                }
                else
                {
                    int sum = list[list.Count - i-1] + list[list.Count - i];//In this we need to take the sum of the diagonal. So it is always the current array index minus the rows
                    Console.Write(sum+" ");
                    list.Add(sum);
                }
            }
            Console.WriteLine();
        }
    }
}
