using System;
namespace SpiralMatrixTraversal;
class SpiralMatrixTraversal 
{
    public static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 1,2,3,4},
            { 5,6,7,8},
            { 9,10,11,12},
            {13,14,15,16}
        };
        TraverseMatrixInSpiral(matrix);
    }
    public static void TraverseMatrixInSpiral(int[,] matrix)
    {
        int top = 0;
        int bottom = matrix.GetLength(0) - 1;
        int left = 0;
        int right = matrix.GetLength(1) - 1;
        while (top<=bottom && left<=right)
        {
            for(int i=left;i<=right;i++)
            {
                Console.Write(matrix[top,i]+" ");
            }
            top++;
            Console.WriteLine();
            for (int i=top;i<=bottom;i++)
            {
                Console.Write(matrix[i,right]+" ");
            }
            right--;
            if (top <= bottom)
            {
                Console.WriteLine();    
                for (int i = right; i >= left; i--)
                {
                    Console.Write(matrix[bottom,i]+" ");
                }
            }
            bottom--;
            if (left<=right)
            {
                Console.WriteLine();
                for (int i = bottom; i >= top; i--)
                {
                    Console.Write(matrix[i,left]+" ");
                }
                Console.WriteLine();
                left++;
            }
        }
    }
}
