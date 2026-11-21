using System;
namespace SeggregateOddAndEvenUsingTwoPointer;
public class Node
{
    public int data;
    public Node next;
    public Node(int data)
    {
        this.data = data;
        this.next = null;
    }
}

public class  SeggregateOddAndEvenUsingTwoPinterApproach
{

    public Node SeggregateOddAndEvenUsingTwoPointer(Node head)
    {
        Node Evenhead = null;
        Node EvenTail = null;
        Node Oddhead = null;
        Node Oddtail = null;
        var current = head;
        while (current != null)
        {
            if (current.data % 2 == 0)
            {
                if (Evenhead==null)
                {
                    Evenhead = current;
                    EvenTail = current;
                }
                else
                {
                    EvenTail.next = current;
                    EvenTail = EvenTail.next;
                }
            }
            else
            {
                if (Oddhead==null)
                {
                    Oddhead = current;
                    Oddtail = current;
                }
                else
                {
                    Oddtail.next = current;
                    Oddtail = Oddtail.next;
                }
            }
            current = current.next;
        }
        if (EvenTail != null)
        {
            EvenTail.next = Oddhead;
        }
        if (Oddtail != null)
        {
            Oddtail.next = null;
        }
        return Evenhead ?? Oddhead;
    }

    public static void PrintList(Node head)
    {
        var current = head;
        while (current != null) {
            Console.Write(current.data + " ");
            current = current.next;
        }
        Console.WriteLine();
    }
    public static void Main()
    {
        Node head = new Node(17);
        head.next = new Node(15);
        head.next.next = new Node(8);
        head.next.next.next = new Node(12);
        head.next.next.next.next = new Node(10);
        head.next.next.next.next.next = new Node(5);
        head.next.next.next.next.next.next = new Node(4);
        Console.WriteLine("Original List:");
        PrintList(head);
                var segregatedHead = new SeggregateOddAndEvenUsingTwoPinterApproach().SeggregateOddAndEvenUsingTwoPointer(head);
        Console.WriteLine("Segregated List:");
        PrintList(segregatedHead);
    }
}