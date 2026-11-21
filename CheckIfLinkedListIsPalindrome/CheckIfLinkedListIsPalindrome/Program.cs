using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks.Dataflow;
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

public class CheckIfLinkedListIsPalindrome 
{
    public bool CheckPalindromeUsingStack(Node head)
    {
        Stack<Node> stack = new Stack<Node>();
        bool isPalindrome = true;
        var current = head;
        while (current!=null)
        {
            stack.Push(current);
            current = current.next;
        }
        var current2 = head;
        while (current2!=null)
        {
            var top = stack.Pop();
            if (top.data == current2.data)
            {
                current2 = current2.next;
            }
            else
            {
                isPalindrome=false;
                return isPalindrome;
            }
        }
        return isPalindrome;
    }
    public static void Main(string[] args)
    {
        Node one = new Node(1);
        Node two = new Node(2);
        Node three = new Node (2);
        Node four = new Node(1);
        one.next = two;
        two.next = three;
        three.next = four;
        CheckIfLinkedListIsPalindrome isPalindrome = new CheckIfLinkedListIsPalindrome();
        if (isPalindrome.CheckPalindromeUsingStack(one))
        {
            Console.WriteLine("The give Linked list is a Palindrome");
        }
        else
        {
            Console.WriteLine("The given Linked List is not a Palindrome");
        }
    }
}
