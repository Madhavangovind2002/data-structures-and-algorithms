using Microsoft.VisualBasic;
using System;
namespace ReverseSinglyLinkedList;

public class Node 
{
    public int data;
    public Node next;

    public Node(int data, Node next)
    {
        this.data = data;
        this.next = next;
    }
    public Node(int data)
    {
        this.data = data;
        this.next = null;
    }
}

public class ReverseSinglyLinkedList
{
    Node head;

    public void Add(int data)
    {
        if (head == null)
        {
            head = new Node(data);
            head.next = null;
        }
        else
        {
            Node current = head;
            while (current.next != null)
            {
                current = current.next;
            }
            current.next = new Node(data);
        }
    }

    public void ReverseLinkedList()
    {
        var current = head;
        Node last = null;
        int count = 1;
        while (current != null)
        {
            if (count==1)
            {
                var temp =current.next;
                current.next = null;
                last = current;
                current = temp;
                count++;
            }
            else
            {
                var temp = current.next;
                current.next=last;
                last = current;
                current = temp;
            }
        }
        head = last;
    }

    public void PrintList(Node head)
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
        ReverseSinglyLinkedList list = new ReverseSinglyLinkedList();
        Console.WriteLine("Enter the total number of Elements in the Array");
        int.TryParse(Console.ReadLine(), out int totalLength);
        if (totalLength !=0)
        {
            for (int i=0;i<totalLength;i++)
            {
                int.TryParse(Console.ReadLine(), out int data);
                list.Add(data);
            }
        }
        list.ReverseLinkedList();
        Console.WriteLine("The Linked List after reversing is");
        list.PrintList(list.head);
    }
}