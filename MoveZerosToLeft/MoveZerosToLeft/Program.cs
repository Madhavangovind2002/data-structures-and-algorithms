using System;
namespace MovesZeroToLeft;
public class MoveZerosToLast 
{
    public static void Main()
    {
        int[] array = { 1, 0, 2, 3, 2, 0, 0, 4, 5, 1};
        int currentZeroIndex = -1;
        //Keeping the index of the first zero found as -1 and then incrementing the index if we found a non zero value and swapping it with that
        for (int index=0;index<=array.Length-1;index++)
        {
            if (currentZeroIndex==-1 && array[index] ==0)
            {
                currentZeroIndex=index;
            }
            else if(currentZeroIndex!=-1 && array[index] != 0)
            {
                array[currentZeroIndex]=array[index];
                array[index]=0;
                currentZeroIndex++;
            }
        }
        Console.WriteLine(string.Join(",",array));
    }
}