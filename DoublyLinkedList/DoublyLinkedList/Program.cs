using System;
namespace DoublyLinkeList;

public class Node
{
    public int data;

    public Node next;

    public Node previous;
    public Node(int data)
    {
        this.data = data;
        this.next = null;
        this.previous = null;
    }

    public Node(int data, Node next)
    {
        this.data = data;
        this.next = next;
        this.previous = null;

    }

    public Node(int data, Node next, Node previous)
    {
        this.data = data;
        this.next = next;
        this.previous = previous;
    }
}

public class  DoublyLinkedList
{
    public Node head;
    public void Add(Node node)
    {
        Node current = head;
        if (current == null)
        {
            head = node;
        }
        else
        {
            while (current?.next != null)
            {
                current = current.next;
            }
            current.next = node;
            node.previous = current;
        }
    }

    public void InsertANodeBeforeHeadInDoublyLinkedList(int data)
    {
        Node nodeToAdd = new Node(data);
        nodeToAdd.next = head;
        head.previous = nodeToAdd;
        head = nodeToAdd;
    }
    public void Remove(int data)
    {
        Node current = head;
        if (current.data == data)
        {
            head = current.next;
            head.previous = null;
        }
        else
        {
            while (current.next != null)
            {
                if (current.data == data && current.next != null)
                {
                    current.previous.next = current.next;
                    current.next.previous = current.previous;
                }
                current = current.next;
            }
            if (current.data == data)
            {
                current.previous.next = null;
            }
        }
    }
    public void Print()
    {
        Node current = head;
        while (current != null)
        {
            Console.Write(current.data + " ");
            current = current.next;
        }

    }

    public void ReverseADoublyLinkedList()
    {
        var current = head;
        Node last =null;
        while (current != null) 
        {
            var temp = current.next;
            current.next =current.previous;
            current.previous = temp;
            last = current;
            current = temp;
        }
        head = last;
    }
    public static void Main(string[] args) 
    {
        var doublyLinkedList = new DoublyLinkedList();
        Console.WriteLine("Enter the total number of Initiay Nodes for the Doubly linked list");
        int.TryParse(Console.ReadLine(), out var result);
        if(result is not 0)
        {
            Console.WriteLine("Enter the elements in the Linked List");
            for (int i=0;i<result;i++)
            {
                int.TryParse(Console.ReadLine(), out var data);
                doublyLinkedList.Add(new Node(data));
            }
        }
        Console.WriteLine("The Doubly Linked List is:");
        doublyLinkedList.Print();
        Console.WriteLine("\nEnter the data to be added to the list");
        int.TryParse(Console.ReadLine(), out var dataToAdd);
        doublyLinkedList.Add(new Node(dataToAdd));
        Console.WriteLine("The Doubly Linked List after adding the new node is:");
        doublyLinkedList.Print();
        Console.WriteLine("\nEnter the data to be removed from the list");
        int.TryParse(Console.ReadLine(), out var dataToRemove);
        doublyLinkedList.Remove(dataToRemove);
        Console.WriteLine("The Doubly Linked List after removing the node is:");
        doublyLinkedList.Print();
        Console.WriteLine("\nEnter the data to be added before the head of the list");
        int.TryParse(Console.ReadLine(), out var dataToAddBeforeHead);
        doublyLinkedList.InsertANodeBeforeHeadInDoublyLinkedList(dataToAddBeforeHead);
        Console.WriteLine("The Doubly Linked List after adding the new node before head is:");
        doublyLinkedList.Print();
        Console.WriteLine("The Linked List after reversing is:");
        doublyLinkedList.ReverseADoublyLinkedList();
        doublyLinkedList.Print();
    }
}

