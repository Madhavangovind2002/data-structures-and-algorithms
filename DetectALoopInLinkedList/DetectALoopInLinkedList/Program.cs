using System;
namespace DetectLoopInALinkedList;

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

public class DetectLoopInALinkedList 
{
    public bool FindWhetherLoopExist(Node head)
    {
        Node slow=head;
        Node fast =head;
        while (fast != null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
            if (slow == fast)
            {
                return true;
            }
        }
        return false;
    }
    public static void Main(string[] args)
    {
        Node first = new Node(1);
        Node second = new Node(2);
        //Node third = new Node(3);
        //Node fourth = new Node(4);
        //Node fifth = new Node(5);
        //fifth.next = third;
        first.next = second;
        //second.next = third;
        //third.next = fourth;
        //fourth.next = fifth;
        DetectLoopInALinkedList detectLoopInALinkedList = new DetectLoopInALinkedList();
        Console.WriteLine($"The Result from the Loop Exist method is {0}",detectLoopInALinkedList.FindWhetherLoopExist(first));
    }
}
