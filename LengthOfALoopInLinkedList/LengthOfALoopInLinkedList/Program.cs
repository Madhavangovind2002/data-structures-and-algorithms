using System;
namespace LengthOfALoopInLinkedList;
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
    }
}

public class LengthOfALoopInLinkedList 
{
    public int LenghtOfALoopInLinkedListUsingTwoPointerApproach(Node head)
    {
        int lenght = 0;
        Node slow = head;
        Node fast = head;
        while (fast!=null && fast.next!=null)
        {
            fast=fast.next.next;
            slow=slow.next;
            if (fast==slow)
            {
                fast=fast.next;
                lenght++;
                while (fast!=slow)
                {
                    lenght++;
                    fast=fast.next;
                }
                break;
            }
        }
        return lenght;
    }

    public int LenghtOfLoopInLinkedUsingDictionaryApproach(Node head)
    {
        Node current=head;
        Dictionary<Node,int> countOfElementsInLinkedlist = new Dictionary<Node, int>();
        int counter = 1;
        while (current != null)
        {
            if (!countOfElementsInLinkedlist.ContainsKey(current))
            {
                countOfElementsInLinkedlist.Add(current, counter);
                counter++;
            }
            else
            {
                return counter - countOfElementsInLinkedlist[current];
            }
            current = current.next;
        }
        return 0;
    }
    public static void Main()
    {
        Node first = new Node(1);
        Node second = new Node(2);
        Node third = new Node(3);
        Node fourth = new Node(4);
        Node fifth = new Node(5);
        Node sixth = new Node(6);
        Node seventh = new Node(7);
        Node eigth = new Node(8);
        Node nine = new Node(9);
        first.next = second;
        second.next = third;
        third.next = fourth;
        fourth.next = fifth;
        fifth.next = sixth;
        sixth.next = seventh;
        seventh.next = eigth;
        eigth.next = nine;
        nine.next = third;
        LengthOfALoopInLinkedList lengthOfALoopInLinkedList = new LengthOfALoopInLinkedList();
        Console.WriteLine($"The lenght of the Linked List using two pointer approach {lengthOfALoopInLinkedList.LenghtOfALoopInLinkedListUsingTwoPointerApproach(first)}");
        Console.WriteLine($"The lenght of the Linked List using dictionary approach {lengthOfALoopInLinkedList.LenghtOfLoopInLinkedUsingDictionaryApproach(first)}");
    }
}
