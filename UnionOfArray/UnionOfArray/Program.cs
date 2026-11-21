using System;

public class UnionOfArray 
{
    public static void Main()
    {
        int[] array1 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int[] array2 = { 2, 3, 4, 4, 5, 11, 12 };
        UnionOfArray unionOfArray = new UnionOfArray();
        var uniofArray=unionOfArray.UnionOfTwoArray(array1, array2);
        List<int> resultantArray = new List<int>();
        foreach (var item in uniofArray.Keys)
        {
            resultantArray.Add(item);
        }
        resultantArray.Sort();
        Console.WriteLine("Union of two array is: ", string.Join(",",resultantArray.ToArray()));
    }
    public IDictionary<int, bool> UnionOfTwoArray(int[] array1, int[] array2)
    {
        IDictionary<int, bool> unionDict = new Dictionary<int, bool>();
        int index1=0, index2=0;
        int totalIteration = array1.Length>array2.Length ? array2.Length : array1.Length;
        while (index1< totalIteration || index2 < totalIteration)
        {
            if (array1[index1] == array2[index2])
            {
                if (unionDict.Count==0)
                    unionDict.Add(array1[index1], true);
                else if(!unionDict.ContainsKey(array1[index1]))
                    unionDict.Add(array1[index1], true);
                index1++;
                index2++;
            }
            else if (array1[index1] != array2[index2])
            {
                if (unionDict.Count==0)
                {
                    unionDict.Add(array1[index1], true);
                    unionDict.Add(array2[index2], true);
                    index1++;
                    index2++;
                }
                else
                {
                    if (!unionDict.ContainsKey(array1[index1]))
                        unionDict.Add(array1[index1], true);
                    if (!unionDict.ContainsKey(array2[index2]))
                        unionDict.Add(array2[index2], true);
                    index1++;
                    index2++;
                }
            }
        }
        if(index1 < array1.Length)
        {
            for (int i = index1; i < array1.Length; i++)
            {
                if (!unionDict.ContainsKey(array1[i]))
                    unionDict.Add(array1[i], true);
            }
        }
        if(index2 < array2.Length)
        {
            for(int i=index2; i < array2.Length; i++)
            {
                if (!unionDict.ContainsKey(array2[i]))
                {
                    unionDict.Add(array2[i], true);
                }
            }
        }
        return unionDict;
    }
}