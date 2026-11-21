public class Node 
{
    public int data;
    public Node Left;
    public Node right;

    public Node(int key)
    {
        data = key;
        Left = null;
        right = null;
    }
}

public class Tree 
{
    public static void Main(string[] args)
    {
        Node root = new Node(4);
        root.Left = new Node(2);
        root.right = new Node(5);
        root.Left.Left = new Node(3);
        root.Left.Left.right = new Node(9);
        root.Left.Left.right.Left = new Node(1);
        root.right.Left=new Node(7);
        root.right.right=new Node(6);
        root.right.right.Left = new Node(8);
        Console.WriteLine("Enter the height of the tree");
        Tree tree = new Tree();
        IList<int> preOrderPath = new List<int>();
        IList<int> inOrderPath = new List<int>();
        IList<int> postOrderPath = new List<int>();
        tree.DisplayTreeInPreOrderTraversal(root, preOrderPath);
        tree.DisplayTreeInInorderTraversal(root, inOrderPath);
        tree.DisplayTreeInPostOrderTraversal(root, postOrderPath);
        Console.WriteLine("Result of Pre Order Traversal");
        Console.WriteLine(string.Join(",", preOrderPath));
        Console.WriteLine("Result of In Order Traversal");
        Console.WriteLine(string.Join(",",inOrderPath));
        Console.WriteLine("Result of Post Order Traversal");
        Console.WriteLine(string.Join(",",postOrderPath));
    }

    public void DisplayTreeInPreOrderTraversal(Node inputTree, IList<int> path)
    {
        path.Add(inputTree.data);
        if (inputTree.Left!=null)
        {
            DisplayTreeInPreOrderTraversal(inputTree.Left, path);
        }
        if (inputTree.right!=null)
        {
            DisplayTreeInPreOrderTraversal(inputTree.right, path);
        }
    }

    public void DisplayTreeInInorderTraversal(Node inputTree, IList<int> path)
    {
        if (inputTree.Left != null)
        {
            DisplayTreeInInorderTraversal(inputTree.Left, path);
        }
        path.Add(inputTree.data);
        if (inputTree.right!=null)
        {
            DisplayTreeInInorderTraversal (inputTree.right, path);
        }
    }

    public void DisplayTreeInPostOrderTraversal(Node inputTree, IList<int> path)
    {
        if (inputTree.Left!=null)
        {
            DisplayTreeInPostOrderTraversal (inputTree.Left, path);
        }
        if (inputTree.right != null)
        {
            DisplayTreeInPostOrderTraversal(inputTree.right, path);
        }
        path.Add(inputTree.data);
    }
}