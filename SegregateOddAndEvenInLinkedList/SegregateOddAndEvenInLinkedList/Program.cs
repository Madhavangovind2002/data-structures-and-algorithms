using System;
namespace SegregateOddAndEvenInLinkedList;
public class Node
{
    public int data;
    public Node next;
    public Node(int data)
    {
        this.data = data;
        this.next = null;
    }

    public Node(int data, Node Next)
    {
        this.data = data;
        this.next = Next;
    }
}

public class LinkedList 
{
    public Node SegreggateOddAndEvent(Node head)
    {
        Node Even=null;
        Node odd = null;
        Node current  = head;
        Node tempNodeForEven=null;
        Node tempNodeForOdd=null;
        while (current!=null)
        {
            if (current.data % 2 == 0)
            {
                if (Even==null)
                {
                    Even = new Node(current.data);
                }
                else
                {
                    var temp = Even;
                    while (temp.next!=null)
                    {
                        temp= temp.next;
                    }
                    temp.next = new Node(current.data);
                }
                
            }
            else
            {
                if (odd==null) 
                {
                   odd = new Node(current.data);
                }
                else
                {
                    var temp = odd;
                    while (temp.next != null)
                    {
                        temp = temp.next;
                    }
                    temp.next = new Node(current.data);
                }
            }
            current = current.next;
        }
        return MergeOddAndEven(odd, Even);
    }
    public Node MergeOddAndEven(Node odd, Node even)
    {
        var current = even;
        if (current == null)
        {
            return odd;
        }
        while (current.next != null)
        {
            current = current.next;
        }
        current.next = odd;
        return even;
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
            Console.Write(current.data + " ");
            current = current.next;
        }
        Console.WriteLine();
        Console.WriteLine("------------------------");
    }
    public static void Main(string[] args)
    {
        Node first = new Node(1);
        Node second = new Node(3);
        Node third = new Node(5);
        first.next = second;
        second.next = third;
        var LinkedList = new LinkedList();
        var newHead = LinkedList.SegreggateOddAndEvent(first);
        PrintList(newHead);
    }
}
