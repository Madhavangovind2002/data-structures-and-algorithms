using System;
namespace SumOfValuesInLinkedList;
public class ListNode 
{
    public int Value { get; set; }
    public ListNode Next { get; set; }
    public ListNode(int value)
    {
        Value = value;
        Next = null;
    }
}

public class SumOfValueInLinkedList 
{
    public ListNode SumOfTwoLinkedList(ListNode headA, ListNode headB)
    {
        var currentA= headA;
        var currentB= headB;
        var sum = 0;
        while (currentA != null && currentB != null) 
        {
            if (currentA!=null)
            {
                sum += currentA.Value;
                currentA = currentA.Next;
            }
            if (currentB!=null)
            {

            }
        }

    }


    public static void Main(string[] args)
    {
        ListNode listNode1 = new ListNode(2);
        listNode1.Next= new ListNode(4);
        listNode1.Next.Next = new ListNode(3);
        ListNode listNode2 = new ListNode(5);
        listNode2.Next= new ListNode(6);
        listNode2.Next = new ListNode(4);
    }
}