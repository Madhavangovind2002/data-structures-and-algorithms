public class Tree
{
    public int data;
    public Tree Left;
    public Tree right;

    public Tree(int key)
    {
        data = key;
        Left = null;
        right = null;
    }
}

public class IterativeInOrderTraversal
{
    public static void Main(string[] args)
    {
        Tree root = new Tree(4);
        root.Left = new Tree(2);
        root.right = new Tree(5);
        root.Left.Left = new Tree(3);
        root.Left.Left.Left = new Tree(10);
        root.Left.Left.right = new Tree(11);
        root.Left.right = new Tree(9);
        root.right.Left = new Tree(7);
        root.right.right = new Tree(6);
        Stack<Tree> tree = new Stack<Tree>();
        List<int> result = new List<int>();
        IterativeInOrderTraversal iterativeInOrderTraversal= new IterativeInOrderTraversal();
        iterativeInOrderTraversal.FindOutInOrdertraversalUsingStack(tree, result, root);
        Console.Write(string.Join(",", result));
    }

    public void FindOutInOrdertraversalUsingStack(Stack<Tree> stack, List<int> result, Tree tree)
    {
        while (true)
        {
            if (tree is not null)
            {
                stack.Push((Tree)tree);
                tree = tree.Left;
            }
            else
            {
                if (stack.Count==0)
                {
                    break;
                }
                var currentNode= stack.Pop();
                result.Add(currentNode.data);
                tree = tree.right;
            }
        }
    }
}