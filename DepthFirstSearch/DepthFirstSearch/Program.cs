public class DepthFirstSearch
{
    public static void Main(string[] args)
    {
        char[,] arr =
        {
            { 'A', 'B', 'C', 'E' },
            { 'S', 'F', 'C', 'S' },
            { 'A', 'D', 'E', 'E' }
        };
        int rows =arr.GetLength(0);
        int cols = arr.GetLength(1);
        bool[,] isVisisted = new bool[rows,cols];
        DepthFirstSearch depthFirstSearch = new DepthFirstSearch();
        depthFirstSearch.DisplayDepthFirstSearch(arr, isVisisted,0,0);
    }

    public void DisplayDepthFirstSearch(char[,] arr, bool[,]isVisisted,int i, int j)
    {
        if (!isVisisted[i, j])
        {
            Console.WriteLine(arr[i, j]);
            isVisisted[i,j] = true;
            if (CheckIfCoOrdinatesAreValid(i - 1, j, arr))
            {
                if (!isVisisted[i - 1, j])
                {
                    DisplayDepthFirstSearch(arr, isVisisted, i-1, j);
                }
            }
            if (CheckIfCoOrdinatesAreValid(i, j + 1, arr))
            {
                if (!isVisisted[i, j + 1])
                {
                    DisplayDepthFirstSearch(arr, isVisisted, i, j + 1);
                }
            }
            if (CheckIfCoOrdinatesAreValid(i + 1, j, arr))
            {
                if (!isVisisted[i + 1, j])
                {
                    DisplayDepthFirstSearch(arr, isVisisted, i + 1, j);
                }
            }
            if (CheckIfCoOrdinatesAreValid(i, j - 1, arr))
            {
                if (!isVisisted[i, j - 1])
                {
                    DisplayDepthFirstSearch(arr, isVisisted, i, j - 1);
                }
            }
        }
    }

    public bool CheckIfCoOrdinatesAreValid(int rows, int cols, char[,] arr)
    {
        if (rows >=0 && rows<arr.GetLength(0))
        {
            if(cols>=0 && cols < arr.GetLength(1))
            {
               return true; 
            }
        }
        return false;
    }
}
