using System;
using System.Diagnostics;
namespace LinkedList;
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

public class LinkedList
{
    public Node head;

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

    public void Remove(int data)
    {
        Node current = head;
        Node previous=head;
        if(current.data == data)
        {
            head = current.next;
            return;
        }
        while (previous?.next != null)
        {
            if (current?.data!=data)
            {
                previous = current;
                current = current.next;
            }
            else if (current?.data==data && current?.next==null)
            {
                previous?.next = null;
                break;
            }
            else if(current?.data==data)
            {
                current=current.next;
                previous.next = current;
                break;
            }
        }
    }

    public bool Search(int data)
    {
        Node current = head;
        while (current != null)
        {
            if (current.data == data)
            {
                return true;
            }
            current = current.next;
        }
        return false;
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


    public int FindLengthOfLinkedLis(Node head)
    {
        int lenght = 1;
        var current =head;
        if (current is null)
        {
            return 0;
        }
        while (current.next!=null)
        {
            lenght++;
            current = current.next;
        }
        return lenght;
    }
    public static void Main(string[] args)
    {
        LinkedList list = new LinkedList();
        Console.WriteLine("Enter the number of Linked List to add:");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the elements of the Linked:");
        for (int i = 0; i < n; i++)
        {
            list.Add(int.Parse(Console.ReadLine()));
        }
        Console.WriteLine("Enter the Element to Insert");
        var elementToAdd = int.Parse(Console.ReadLine());
        list.Add(elementToAdd);
        PrintList(list.head);
        Console.WriteLine("Enter the Element to Remove");
        var elementToRemove = int.Parse(Console.ReadLine());
        list.Remove(elementToRemove);
        PrintList(list.head);
        Console.WriteLine($"The Lenght of the Linked List is {list.FindLengthOfLinkedLis(list.head)}");
        Console.WriteLine("Enter the Element to Search");
        var elementToSearch = int.Parse(Console.ReadLine());
        Console.WriteLine($"Element {(list.Search(elementToSearch) ? "found" : "not found")} in the list.");
    }
}
