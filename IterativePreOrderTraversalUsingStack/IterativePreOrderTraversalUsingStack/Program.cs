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

public class IterativePreOrderUsingStack 
{
    public static void Main(string[] args)
    {
        Tree root = new Tree(4);
        root.Left = new Tree(2);
        root.right = new Tree(5);
        root.Left.Left = new Tree(3);
        root.Left.Left.Left= new Tree(10);
        root.Left.Left.right = new Tree(11);
        root.Left.right = new Tree(9);
        root.right.Left = new Tree(7);
        root.right.right = new Tree(6);
        Stack<Tree> tree = new Stack<Tree>();
        List<int> result = new List<int>();
        IterativePreOrderUsingStack iterativePreOrderUsingStack = new IterativePreOrderUsingStack();
        iterativePreOrderUsingStack.GetIterativePreOrderTraversal(result, tree, root);
        Console.WriteLine(string.Join(",",result));
    }

    public void GetIterativePreOrderTraversal(List<int> result, Stack<Tree> tree, Tree treeNode)
    {
        tree.Push(treeNode);
        while (tree.Count!=0)
        {
            var currentNode = tree.Pop();
            result.Add(currentNode.data);
            if (currentNode.right!=null)
            {
                tree.Push(currentNode.right);
            }
            if (currentNode.Left!=null)
            {
                tree.Push(currentNode.Left);
            }
        }
    }
}
