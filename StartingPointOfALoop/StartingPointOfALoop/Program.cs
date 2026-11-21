using System;
namespace StartingPointOfALoop;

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

public class StartingPointOfALoop 
{
    public Node StartingPointOfALoopUsingDictionary(Node head)
    {
        Dictionary<Node, int> countOfParticularNode = new Dictionary<Node, int>();
        var current = head;
        Node startingPointOfLoop = null;
        while (current!= null)
        {
            if (!countOfParticularNode.ContainsKey(current))
            {
                countOfParticularNode.Add(current, 1);

            }
            else if(countOfParticularNode.ContainsKey(current))
            {
                startingPointOfLoop = current;
                break;
            }
            current = current.next;
        }
        return startingPointOfLoop;
    }
    public Node GetStartingOfLoopUsingTwoPointerApproach(Node head)
    {
        Node startingPointOfLoop = null;
        Node slow =head;
        Node fast =head;
        while (fast!=null && fast.next!=null)
        {
            slow = slow.next;
            fast = fast.next.next;
            if (fast == slow)
            {
                slow = head;
                while (slow != fast)
                {
                    slow = slow.next;
                    fast = fast.next;
                }
                startingPointOfLoop = slow;
                break;
            }
        }
        return startingPointOfLoop;
    }
    public static void Main(string[] args)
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
        StartingPointOfALoop startingPointOfALoop = new StartingPointOfALoop();
        var result1 = startingPointOfALoop.StartingPointOfALoopUsingDictionary(first);
        var result2 = startingPointOfALoop.GetStartingOfLoopUsingTwoPointerApproach(first);
        Console.WriteLine($"The starting point of the Loop is {result1.data}");
        Console.WriteLine($"The starting point of the Loop is {result2.data}");
    }
}
