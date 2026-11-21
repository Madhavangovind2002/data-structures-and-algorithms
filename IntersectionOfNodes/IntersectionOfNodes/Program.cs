using System;
namespace IntersectionOFTwoArray;
public class ListNode 
{ 
    public int val;
    public ListNode next;
    public ListNode(int val=0, ListNode next=null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public void InsertNode(ListNode head, int value)
    {
        if (head==null)
        {
            head = new ListNode(value);
            return;
        }
        ListNode current = head;
        while (current.next != null)
        {
            current = current.next;
        }
        current.next = new ListNode(value);
    }
    public ListNode GetIntersectionNode(ListNode headA, ListNode headB)
    {
        Dictionary<ListNode, bool> visited = new Dictionary<ListNode, bool>();
        ListNode currentA = headA;
        ListNode currentB = headB;
        while (currentA!=null)
        {
            visited.Add(currentA, true);
            currentA = currentA.next;
        }
        while (currentB!=null)
        {
            if(visited.ContainsKey(currentB))
            {
                return currentB;
            }
            currentB = currentB.next;
        }
        return null;
    }
    public static void Main(string[] args)
    {
        ListNode headA = new ListNode(1);
        Solution solution = new Solution();
        solution.InsertNode(headA, 3);
        solution.InsertNode(headA, 1);
        solution.InsertNode(headA, 2);
        solution.InsertNode(headA, 4);
        ListNode headB = new ListNode(3);
        var headOfIntersection = headA.next.next.next;
        headB.next = headOfIntersection;
        var result = solution.GetIntersectionNode(headA, headB);
        if (result is not null)
        {
            Console.WriteLine($"The intersection of two array is {result.val}");
        }
    }
}