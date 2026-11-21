using System;
namespace PermutationOfString
{
    public class PermutationOfString
    {
        public static void Main()
        {
            int[] arr = { 3, 2, 1 };
            var originalArray = arr.ToArray();
            Array.Sort(arr);
            var result = Permute(arr);
            var nextPermutationIndex = result.FindIndex(x=>x.SequenceEqual(originalArray));
            var nextNumber = result.ElementAt((nextPermutationIndex+1)%result.Count);
        }

        public static List<List<int>> Permute(int[] arr)
        {
            List<List<int>> result = new List<List<int>>();
            IterateThroughArray(arr,result,0,arr.Length-1);
            return result;
        }

        public static void IterateThroughArray(int[] arr, List<List<int>> result, int start, int end)
        {
            if (start==end)
            {
                result.Add(new List<int>(arr.ToList()));
                return;
            }
            else
            {
                for(int i=start; i<=end; i++)
                {
                    Swap(arr, start,i);
                    IterateThroughArray(arr, result, start + 1, end);
                    Swap(arr, start,i);
                }
            }
        }

        public static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}