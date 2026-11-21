using System;
namespace AllocateMinimumPages;
public class AllocateMinimumPages 
{
    public static void Main(string[] args)
    {
        int[] bookPages= { 10, 20, 30, 40, 50 };
        int totalNumberOfStudents = 2;
        var result = AlloateMinimumPagesForEachStudents(bookPages, totalNumberOfStudents);
        Console.WriteLine(result);
    }

    public static int AlloateMinimumPagesForEachStudents(int[] books, int totalNumberOfStudents)
    {
        int low = 0;
        int high = books.Sum();
        while (low<=high)
        {
            int mid= (low + high) / 2;
            int requiredStudents = CalculateNumberOfStudentsRequired(books, mid);
            if (requiredStudents>totalNumberOfStudents)
            {
                low=mid+1;
            }
            else
            {
                high=mid-1;
            }
        }
        return low;
    }

    public static int CalculateNumberOfStudentsRequired(int[] books, int minimumPages)
    {
        int currentPagesCount = 0;
        int totalStudentsCount = 1;
        for (int i=0;i<books.Length;i++) 
        {
            currentPagesCount= currentPagesCount + books[i];
            if(currentPagesCount > minimumPages)
            {
                totalStudentsCount++;
                currentPagesCount = books[i];
            }
        }
        return totalStudentsCount;
    }
}
