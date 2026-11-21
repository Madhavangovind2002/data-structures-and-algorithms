using System;
public class RotateArrayByMentionedIteration
{
    public static void Main(string[] args)
    {
        int[] array = { 1,2,3,4,5,6,7};
        RotateArrayByMentionedIteration rotate = new RotateArrayByMentionedIteration();
        array=rotate.RotateArrayByNumberOfTimesMentioned(2, array);
        Console.WriteLine(string.Join(",", array));
    }
    public int[] RotateArrayByNumberOfTimesMentioned(int times, int[] array)
    {
        int currentIteration = 0;
        int pointer1 = 0;
        int pointer2 = array.Length -times;
        while (currentIteration<times)
        {
            int temp = array[pointer1];
            array[pointer1] = array[pointer2];
            array[pointer2] = temp;pointer1++;pointer2++;
            currentIteration++;
        }
        return array;
    }
}