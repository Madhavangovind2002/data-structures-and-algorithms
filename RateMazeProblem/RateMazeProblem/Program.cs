public class RateMazeProblem
{
    public static void Main(string[] args)
    {
        int[][] grid = [[1, 0, 0, 0], [1, 1, 0, 1], [1, 1, 0, 0], [0, 1, 1, 1]];
        bool[,] isVisited = new bool[grid.Length,grid[0].Length];
        List<string> possiblePath = new List<string>();
        RateMazeProblem rateMazeProblem = new RateMazeProblem();
        rateMazeProblem.GetListOfPossibleWaystoReachEnd(possiblePath,0,0,grid,"", isVisited);
        Console.WriteLine(string.Join(",",possiblePath));
    }

    public void GetListOfPossibleWaystoReachEnd(List<string> possiblePath, int row, int column, int[][] grid, string currentpath, bool[,] isVisited)
    {
        if (row == grid.Length - 1 && column == grid[0].Length - 1)
        {
            possiblePath.Add(currentpath);
            return;
        }
        isVisited[row, column] = true;
        if (CheckIfPathIsValid(row + 1, column, grid))
        {
            if (grid[row + 1][column] == 1 && isVisited[row + 1, column] != true)
            {
                GetListOfPossibleWaystoReachEnd(possiblePath, row + 1, column, grid, currentpath += "D", isVisited);
            }
        }
        if (CheckIfPathIsValid(row, column - 1, grid))
        {
            if (grid[row][column - 1] == 1 && isVisited[row, column - 1] != true)
            {
                GetListOfPossibleWaystoReachEnd(possiblePath, row, column - 1, grid, currentpath += "L", isVisited);
            }
        }
        if (CheckIfPathIsValid(row, column + 1, grid))
        {
            if (grid[row][column + 1] == 1 && isVisited[row, column + 1] != true)
            {
                GetListOfPossibleWaystoReachEnd(possiblePath, row, column + 1, grid, currentpath += "R", isVisited);
            }
        }
        if (CheckIfPathIsValid(row - 1, column, grid))
        {
            if (grid[row - 1][column] == 1 && isVisited[row - 1, column] != true)
            {
                GetListOfPossibleWaystoReachEnd(possiblePath, row - 1, column, grid, currentpath += "U", isVisited);
            }
        }
        isVisited[row, column] = false;
    }

    public bool CheckIfPathIsValid(int row, int col, int[][]grid)
    {
        if (row>=0&& row<grid.Length && col>=0 && col < grid[0].Length)
        {
            return true;
        }
        return false;
    }
}