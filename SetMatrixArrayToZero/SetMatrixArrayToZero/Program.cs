using System;
using System.Data.Common;
namespace SetMatrixToZero;
public class SetMatrixArrayToZero
{
    public static void Main(string[] args)
    {
        int[,] matrix = {
            {1,1,1},
            {1,0,1},
            {1,1,1}};
        Dictionary<int, int>PositionsofZeros= new Dictionary<int, int>();
        for (int i=0;i<matrix.GetLength(0);i++)
        {
            for (int j=0;j<matrix.GetLength(1);j++)
            {
                if(matrix[i,j]==0)
                {
                    PositionsofZeros.Add(j,i);
                }
            }
        }
        SetMatrixArrayToZero obj= new SetMatrixArrayToZero();
        obj.SetZeros(PositionsofZeros, matrix);
        for(int i=0;i<matrix.GetLength(0);i++)
        {
            for(int j=0;j<matrix.GetLength(1);j++)
            {
                Console.Write(matrix[i,j]+" ");
            }
            Console.WriteLine();
        }

    }
    public void SetZeros(Dictionary<int, int>Positons, int[,]matrix)
    {
        foreach(var column in Positons.Keys)
        {
            var row = Positons[column];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                matrix[i, column] = 0;
            }
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                matrix[row, i] = 0;
            }
        }
    }
}