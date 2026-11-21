using System;
namespace SequenceOfKLength;
public class SequenceOfKLenght 
{
    public static void Main()
    {
        int n = 5;
        int k = 3;
        var result=GenerateAllSequence(n,k);
        foreach(var seq in result)
        {
            Console.WriteLine(string.Join(", ",seq));
        }
    }

    public static List<List<int>> GenerateAllSequence(int n, int k)
    {
        List<List<int>> result = new List<List<int>>();
        int[] arr = new int[k];
        ListOfSequenceByBacktTracking(result,0,n,k,arr);
        return result;
    }
    public static void ListOfSequenceByBacktTracking(List<List<int>> result, int len, int n, int k, int[] arr)
    {
        if (len == k)
        {
            result.Add(new List<int>(arr));
            return;
        }

        int i= len==0 ? 1 : arr[len-1]+1;
        len++;
        while (i<=n)
        {
            arr[len - 1] = i;
            ListOfSequenceByBacktTracking(result,len,n,k,arr);
            i++;
        }
        len--;
    }
}
