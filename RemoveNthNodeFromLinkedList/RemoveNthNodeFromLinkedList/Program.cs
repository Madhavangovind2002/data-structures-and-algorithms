using System;
namespace RemoveNthNodeFromLinkedList;
public class Node 
{
    public int Value { get; set; }
    public Node Next { get; set; }
    public Node(int value) 
    {
        Value = value;
        Next = null;
    }
    public Node(int value, Node head)
    {
        Value = value;
        Next = head;
    }
}

public class LinkedList 
{
    public Node RemoveNthNodeFromLinkedListByLength(Node head, int N, int length)
    {
        var current = head;
        int count = 1;
        while (current != null)
        {
            if (count == length - N)
            {
                current.Next = current.Next.Next;
            }
            current = current.Next;
            count++;
        }
        return head;
    }

    public Node RemoveNthNodeByUsingTwoPointerApproach(Node head, int N)
    {
        var dummy = new Node(0, head);
        var slow = new Node(0, head);
        var fast = new Node(0, head);
        for (int i = 0; i <= N; i++)
        {
            fast = fast.Next;
        }
        while (fast != null)
        {
            fast = fast.Next;
            slow = slow.Next;
        }
        slow.Next = slow.Next.Next;
        return head;
    }

    public int FindLengthOfLinkedList(Node head)
    {
        int length = 0;
        Node current = head;
        while (current != null)
        {
            length++;
            current = current.Next;
        }
        return length;
    }
    public void PrintLinkedList(Node head)
    {
        Node current = head;
        while (current != null)
        {
            Console.Write(current.Value + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
    public static void Main(string[] args)
    {
        Node first = new Node(1);
        var removeNthNode = new LinkedList();
        int length = removeNthNode.FindLengthOfLinkedList(first);
        //if (length==1)
        //{
        //    first = null;
        //}
        //else
        //{
        //    var result = removeNthNode.RemoveNthNodeFromLinkedListByLength(first, 1, length);
        //    removeNthNode.PrintLinkedList(result);
        //}
        var result1 = removeNthNode.RemoveNthNodeByUsingTwoPointerApproach(first, 1);
        removeNthNode.PrintLinkedList(result1);
    }
}
