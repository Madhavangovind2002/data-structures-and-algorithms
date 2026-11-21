public class WordSearchProblem
{
    public static void Main(string[] args)
    {
        char[][] arr =
        [
           ['A', 'B', 'C', 'E'], ['S', 'F', 'C', 'S'],['A', 'D', 'E', 'E']
        ];
        var targetString = "ABCCED";
        int rows = arr.Length;
        int cols = arr[0].Length;
        bool[,] isVisisted = new bool[rows, cols];
        WordSearchProblem depthFirstSearch = new WordSearchProblem();
        List<string> result = new List<string>();
        depthFirstSearch.CheckIfWordExist(arr,isVisisted,targetString,result);
        if (result.Contains(targetString))
        {
            Console.WriteLine("The string is present in the Matrix");
        }
        else
        {
            Console.WriteLine("The string is not present in the matrix");
        }
    }
    public void CheckIfWordExist(char[][] arr, bool[,] isVisisted,string targetString, List<string> result)
    {
        for (int i=0;i< arr.Length; i++)
        {
            for (int j=0;j< arr[0].Length; j++)
            {
                DisplayDepthFirstSearch(arr, isVisisted, i, j, targetString, "", result);
            }
        }
    }
    public void DisplayDepthFirstSearch(char[][] arr, bool[,] isVisisted, int i, int j, string targetString, string currentString, List<string> result)
    {
        currentString = currentString + arr[i][j];
        if (currentString.Length>=targetString.Length)
        {
            if (currentString==targetString)
            {
                result.Add(new string(currentString));
            }
            return;
        }
        Console.WriteLine(arr[i][j]);
        isVisisted[i, j] = true;
        if (CheckIfCoOrdinatesAreValid(i - 1, j, arr))
        {
            DisplayDepthFirstSearch(arr, isVisisted, i - 1, j,targetString,currentString, result);
        }
        if (CheckIfCoOrdinatesAreValid(i, j + 1, arr))
        {
            DisplayDepthFirstSearch(arr, isVisisted, i, j + 1, targetString, currentString, result);
        }
        if (CheckIfCoOrdinatesAreValid(i + 1, j, arr))
        {
            DisplayDepthFirstSearch(arr, isVisisted, i + 1, j, targetString, currentString, result);
        }
        if (CheckIfCoOrdinatesAreValid(i, j - 1, arr))
        {
            DisplayDepthFirstSearch(arr, isVisisted, i, j - 1, targetString, currentString,result);
        }
    }

    public bool CheckIfCoOrdinatesAreValid(int rows, int cols, char[][] arr)
    {
        if (rows >= 0 && rows < arr.Length)
        {
            if (cols >= 0 && cols < arr[0].Length)
            {
                return true;
            }
        }
        return false;
    }
}