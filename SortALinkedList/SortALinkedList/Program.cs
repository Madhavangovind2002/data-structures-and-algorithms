using System;
namespace SortALinkedList;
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

public class SortALinkedList 
{
    public ListNode SortLinkedList(ListNode head)
    {
        var slow = head;
        if (head==null)
        {
            return null;
        }
        while (slow.next!=null)
        {
            var fast = slow.next;
            var valtoSwap = fast;
            while (fast!=null)
            {
                if(fast.val<slow.val && fast.val<valtoSwap.val)
                {
                    valtoSwap = fast;
                }
                fast = fast.next;
            }
            if (slow.val>valtoSwap.val)
            {
                var temp = slow.val;
                slow.val = valtoSwap.val;
                valtoSwap.val = temp;
            }
            slow = slow.next;
        }
        return head;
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
        ListNode listNode = null;
        //listNode.next = new ListNode(20);
        //listNode.next.next = new ListNode(60);
        //listNode.next.next.next = new ListNode(10);
        //listNode.next.next.next.next = new ListNode(50);
        //listNode.next.next.next.next.next = new ListNode(30);
        SortALinkedList sortALinkedList = new SortALinkedList();
        var result = sortALinkedList.SortLinkedList(listNode);
        sortALinkedList.PrintList(result);
    }
}
