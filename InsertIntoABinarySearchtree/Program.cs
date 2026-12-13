using System;
using System.Collections.Generic;

public class Node
{
    public int data;
    public Node Left;
    public Node Right;

    public Node(int data)
    {
        this.data = data;
        this.Left = null;
        this.Right = null;
    }
}

public class InserIntoBinaryTree
{
    public static void Main(string[] args)
    {
        Node root = new Node(4);
        root.Left = new Node(2);
        root.Right = new Node(7);
        root.Left.Left = new Node(1);
        root.Left.Right = new Node(3);
        var dataToInsert = int.Parse(Console.ReadLine());
        InserIntoBinaryTree inserIntoBinaryTree = new InserIntoBinaryTree();
        inserIntoBinaryTree.InsertDataIntoBST(root, null, dataToInsert);
        IList<int> inOrderPath = new List<int>();
        inserIntoBinaryTree.DisplayTreeInInorderTraversal(root, inOrderPath);
        Console.WriteLine(string.Join(",", inOrderPath));
    }
    public void InsertDataIntoBST(Node root, Node previousNode, int dataToInsert)
    {
        if (root == null)
        {
            root = new Node(dataToInsert);
            if (root.data > previousNode.data)
            {
                previousNode.Right = root;
            }
            else
            {
                previousNode.Left = root;
            }
            return;
        }
        if (root.data < dataToInsert)
        {
            InsertDataIntoBST(root.Right, root, dataToInsert);
        }
        else if (root.data > dataToInsert)
        {
            InsertDataIntoBST(root.Left, root, dataToInsert);
        }
    }
    public void DisplayTreeInInorderTraversal(Node inputTree, IList<int> path)
    {
        if (inputTree.Left != null)
        {
            DisplayTreeInInorderTraversal(inputTree.Left, path);
        }
        path.Add(inputTree.data);
        if (inputTree.Right != null)
        {
            DisplayTreeInInorderTraversal(inputTree.Right, path);
        }
    }
}