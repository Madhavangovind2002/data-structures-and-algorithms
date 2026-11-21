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

public class LevelOrderTraversal
{
    public static void Main(string[] args)
    {
        Tree root = new Tree(4);
        root.Left = new Tree(2);
        root.right = new Tree(5);
        root.Left.Left = new Tree(3);
        root.Left.right = new Tree(9);
        root.right.Left = new Tree(7);
        root.right.right = new Tree(6);
        List<int> result = new List<int>();
        Queue<Tree> queue = new Queue<Tree>();
        LevelOrderTraversal levelOrderTraversal = new LevelOrderTraversal();
        levelOrderTraversal.DisplayTreeInLevelOrderTraversal(root, result, queue);
        Console.WriteLine(string.Join(",",result));
    }

    public void DisplayTreeInLevelOrderTraversal(Tree Node, List<int> result, Queue<Tree> queue)
    {
        if (result.Count==0)
        {
            result.Add(Node.data);
            if (Node.Left!=null)
            {
                queue.Enqueue(Node.Left);
            }
            if (Node.right !=null)
            {
                queue.Enqueue(Node.right);
            }
        }

        while (queue.Count!=0)
        {
            var currentNode= queue.Dequeue();
            result.Add(currentNode.data);
            if (currentNode.Left!=null)
            {
                queue.Enqueue(currentNode.Left);
            }
            if(currentNode.right!=null)
            {
                queue.Enqueue(currentNode.right);
            }
        }
    }
}