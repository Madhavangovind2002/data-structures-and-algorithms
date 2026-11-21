public class StackSorting
{
    public static void Main(string[] args)
    {
        Stack<int> stack = new Stack<int>([10, 20, -5, 7, 15]);
        StackSorting stackSorting = new StackSorting();
        stackSorting.SortStack(stack);
        Console.WriteLine("The stack after sorting is");
        var stacktoReverse = new Stack<int>([10, 20, -5, 7, 15]);
        Dictionary<int, int> listOfProcessedValues = new Dictionary<int, int>();
        stackSorting.ReverseStack(stacktoReverse);
        Console.WriteLine(string.Join(",", stack));
        Console.WriteLine("Stack after reversing");
        Console.WriteLine(string.Join(",", stacktoReverse));
    }
    public void SortStack(Stack<int> stack)
    {
        if (stack.Count!=0)
        {
            int temp = stack.First();
            stack.Pop();
            SortStack(stack);
            Insert(stack, temp);
        }
    }

    public void Insert(Stack<int> stack, int temp)
    {
        if (stack.Count == 0)
        {
            stack.Push(temp);
            return;
        }

        if (stack.First() > temp)
        {
            int last = stack.Pop();
            Insert(stack, temp);
            stack.Push(last);
        }
        else
        {
            stack.Push(temp);
        }
    }
    
    public void ReverseStack(Stack<int> stack)
    {
        if (stack.Count!=0)
        {
            int temp = stack.Pop();
            ReverseStack(stack);
            InsertAtBottom(stack, temp);
        }
    }

    public void InsertAtBottom(Stack<int> stack, int temp)
    {
        if (stack.Count==0)
        {
            stack.Push(temp);
            return;
        }
        int currentTop = stack.Pop();
        InsertAtBottom(stack, temp);
        stack.Push(currentTop);
    }
}