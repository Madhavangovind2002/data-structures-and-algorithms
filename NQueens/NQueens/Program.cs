public class NQueens 
{
    public static void Main(string[] args)
    {
        int n = 4;
        char[,] board = new char[n,n];
        for (int i=0;i<board.GetLength(0);i++)
        {
            for (int j=0;j<board.GetLength(1);j++)
            {
                board[i, j] = '.';
            }
        }
        NQueens nqueens = new NQueens();
        List<char[,]> listofPossibleCombinations = new List<char[,]>();
        nqueens.GetBoardwithPlacedQueens(board,0,listofPossibleCombinations);
        foreach(var combinations in listofPossibleCombinations)
        {
            Console.WriteLine(combinations);
        }
    }

    public void GetBoardwithPlacedQueens(char[,]board, int column, List<char[,]> listofPossibleCombinations)
    {
        if (column==board.Length)
        {
            char[,] newboard = board;   
            listofPossibleCombinations.Add(newboard);
        }

        for (int i=0;i<board.GetLength(0);i++)
        {
            if (CheckIfQueenIsPlacable(i, column, board) && CheckIfQueensAttack(i, column, board))
            {
                board[i, column] = 'Q';
                GetBoardwithPlacedQueens(board, column+1, listofPossibleCombinations);
                board[i, column] = '.';
            }
        }
    }
    public bool CheckIfQueenIsPlacable(int row,int column, char[,]board)
    {
        for (int i=0;i<board.GetLength(1);i++)
        {
            if (board[row,i]=='Q')
            {
                return false;
            }
        }
        for (int i=0;i<board.GetLength(0);i++)
        {
            if (board[i,column]=='Q')
            {
                return false;
            }
        }

        return true;
    }

    public bool CheckIfQueensAttack(int row, int column, char[,] board)
    {
        int ulrow = row;
        int ulColumn = column;
        //Check the UpperLeft Part of it
        while (ulColumn >= 0 && ulrow >= 0)
        {
            if (board[ulColumn, ulrow] =='Q')
            {
                return false;
            }
            ulrow--;
            ulColumn--;
        }
        //Check the Lower Right part of it
        int lrrow = row;
        int lrColumn = column;
        while (lrrow<= board.GetLength(0)-1 && lrColumn<= board.GetLength(1)-1)
        {
            if (board[lrrow,lrColumn]=='Q')
            {
                return false;
            }
            lrrow++;
            lrColumn++;
        }
        //Check the Upper right part of it
        int urrow =row;
        int urColumn = column;
        while (urColumn<=board.GetLength(1)-1 && urrow >=0)
        {
            if (board[urrow,urColumn]=='Q')
            {
                return false;
            }
            urrow--;
            urColumn++;
        }
        //Check the lower left part of it
        int llrow=row;
        int llcolumn = column;
        while (llrow<=board.GetLength(0)-1 && llcolumn>=0)
        {
            if (board[llrow,llcolumn]=='Q')
            {
                return false;
            }
            llcolumn--;
            llrow++;
        }
        return true;
    }
}
