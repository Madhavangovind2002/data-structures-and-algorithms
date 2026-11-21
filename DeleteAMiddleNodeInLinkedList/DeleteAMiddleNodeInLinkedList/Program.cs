using System;
namespace DeleteAMiddleNodeInLinkedList;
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
public class DeleteAMiddleNodeInLinkedList
{
    public ListNode DeleteMiddleNodeInLinkedList(ListNode head)
    {
        var dummy = new ListNode(0, head);
        var nodeBeforeSlow = dummy;
        var slow = head;
        var fast = head;
        while (fast != null && fast.next != null)
        {
            fast = fast.next.next;
            slow = slow.next;
            nodeBeforeSlow = nodeBeforeSlow.next;
        }
        nodeBeforeSlow.next = slow.next;
        return dummy.next;
    }
    public void PrintList(ListNode head)
    {
        var current = head;
        while (current != null)
        {
            Console.Write(current.val + " ");
            current = current.next;
        }
        Console.WriteLine();
    }
    public static void Main(string[] args)
    {
        ListNode first = new ListNode(1);
        ListNode second = new ListNode(2);
        ListNode third = new ListNode(3);
        ListNode fourth = new ListNode(4);
        first.next = second;
        second.next = third;
        third.next = fourth;

        var list = new DeleteAMiddleNodeInLinkedList();
        Console.WriteLine("Original List:");
        list.PrintList(first);

        var newHead = list.DeleteMiddleNodeInLinkedList(first);
        Console.WriteLine("List After Deleting Middle Node:");
        list.PrintList(newHead);
    }
}