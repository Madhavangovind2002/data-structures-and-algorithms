using System;
namespace MiddleElementOfLinkedList;
public class Node 
{
    public int Data;
    public Node Next;

    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}

public class LinkedList
{
    public Node head;

    public int FindingMiddleElementUsingTwoPointer()
    {
        var current = head;
        var slow = head;
        var fast = head;
        while (current != null)
        {
            if (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }
            else
            {
                break;      
            }
        }
        return slow.Data;
    }

    public int FindingMiddleElementUsingCount()
    {
        var current = head;
        int count = 0;
        while (current != null)
        {
            count++;
            current = current.Next;
        }
        int middleIndex = count / 2;
        middleIndex = middleIndex + 1;
        current = head;
        int currentCount = 1;
        while (current != null && currentCount < middleIndex)
        {
            current = current.Next;
            currentCount++;
        }
        return current.Data;
    }

    public void Add(int data)
    {
        if (head == null)
        {
            head = new Node(data);
            head.Next = null;
        }
        else
        {
            Node current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = new Node(data);
        }
    }
    public static void PrintList(Node head)
    {
        if (head == null)
            return;
        var current = head;
        Console.WriteLine("Elements in the List:");
        Console.WriteLine("------------------------");
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
        Console.WriteLine("------------------------");
    }
    public static void Main(string[] args)
    {
        LinkedList linkedList = new LinkedList();
        Console.WriteLine("Enter the total number of elements in the List");
        int.TryParse(Console.ReadLine(), out int result);
        Console.WriteLine("Enter the Elements in the Array");
        if (result != 0)
        {
            for (int i = 0; i < result; i++)
            {
                int.TryParse(Console.ReadLine(), out int value);
                if (value is not 0)
                {
                    linkedList.Add(value);
                }
            }
        }
        Console.WriteLine("\nThe middle element by using the Tortise method is");
        Console.WriteLine(linkedList.FindingMiddleElementUsingTwoPointer());
        Console.WriteLine("\nThe Middle element by using the BruteForce(Count) method is");
        Console.WriteLine(linkedList.FindingMiddleElementUsingCount());

    }
}