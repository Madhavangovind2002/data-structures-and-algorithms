using System;
using System.Xml.Linq;
namespace SwapTwoElementsInLinkedList;
public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public ListNode SwapTwoElementsByUsingTwoPointerApproach(ListNode head, int n)
    {
        ListNode dummy = new ListNode(0, head);
        ListNode slow = dummy;
        ListNode fast = dummy;
        ListNode swapNode = dummy;
        for (int i=0;i<n;i++)
        {
            swapNode = swapNode.next;
            fast = fast.next;
        }
        while (fast!=null)
        {
            fast = fast.next;
            slow = slow.next;
        }
        var temp = swapNode.val;
        swapNode.val = slow.val;
        slow.val = temp;
        return dummy.next;
    }
    public void PrintLinkedList(ListNode head)
    {
        ListNode current = head;
        while (current != null)
        {
            Console.Write(current.val + " ");
            current = current.next;
        }
        Console.WriteLine();
    }
    public static void Main(string[] args)
    {
        ListNode first = new ListNode(7);
        ListNode second = new ListNode(9);
        ListNode third = new ListNode(6);
        ListNode fourth = new ListNode(6);
        ListNode fifth = new ListNode(7);
        ListNode sixth  = new ListNode(8);
        ListNode seventh = new ListNode(3);
        ListNode eight = new ListNode(0);
        ListNode nine = new ListNode(9);
        ListNode ten = new ListNode(5);
        first.next = second;
        second.next = third;
        third.next = fourth;
        fourth.next = fifth;
        fifth.next = sixth;
        sixth.next = seventh;
        seventh.next = eight;
        eight.next = nine;
        nine.next = ten;
        var nodetoSwap =new Solution();
        var result=nodetoSwap.SwapTwoElementsByUsingTwoPointerApproach(first, 5);
        nodetoSwap.PrintLinkedList(result);
    }
}