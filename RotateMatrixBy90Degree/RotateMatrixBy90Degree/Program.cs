using System;
namespace RotateMatrixBy90Degree;
public class RotateMatrix
{
    /// <summary>
    /// In this approach we are first performing diagonal transpose of the matrix and then reversing each row of the matrix to get the rotated matrix by 90 degree.
    /// In the general approach we will creating a new matrix and will be placing the each row of the matrix to the each column of the matrix.
    /// </summary>
    /// <param name="args"></param>
    public static void Main(string[] args)
    {
        int[,] matrix = { { 1,2,3,4,5},
                           {6,7,8,9,10},
                           {11,12,13,14,15},
                           {16,17,18,19,20 },
                           { 21,22,23,24,25}        };
        Console.WriteLine("Original Matrix:");
        RotateMatrix rotateMatrix=new RotateMatrix();
        rotateMatrix.DiagonalTransposeOfMatrix(matrix);
        rotateMatrix.ReverseEachRowofMatrix(matrix);
        Console.WriteLine("Rotated Matrix");
        for (int i=0;i<matrix.GetLength(0);i++)
        {
            for(int j=0;j<matrix.GetLength(1);j++)
            {
                Console.Write(matrix[i,j]+" ");
            }
            Console.WriteLine();
        }
    }
    public void DiagonalTransposeOfMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = i + 1; j < matrix.GetLength(1); j++)
            {
                int temp=matrix[i,j];
                matrix[i,j]=matrix[j,i];
                matrix[j,i]=temp;
            }
        }
        Console.WriteLine("Diagonal Transpose of Matrix:");
        for (int i=0;i<matrix.GetLength(0);i++)
        {
            for (int j=0;j<matrix.GetLength(1);j++)
            {
                Console.Write(matrix[i,j]+" ");
            }
            Console.WriteLine();
        }
    }
    public void ReverseEachRowofMatrix(int[,]matrix)
    {
        for (int i=0;i<matrix.GetLength(0);i++)
        {
            int pointer1=0;
            int pointer2=matrix.GetLength(1)-1;
            int mid=matrix.GetLength(1)/2;
            while (pointer1<=mid && pointer2>mid)
            {
                int temp=matrix[i,pointer1];
                matrix[i,pointer1]=matrix[i,pointer2];
                matrix[i,pointer2]=temp;
                pointer1++;
                pointer2--;
            }
        }
    }
}