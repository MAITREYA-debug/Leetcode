/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        
        if (list1 == null) return list2;
        if (list2 == null) return list1;

            ListNode temp1 = null;
            ListNode temp2 = null;

        if(list2.val < list1.val){
            temp1 = list2;
            temp2 = list1;
            list1 = list2;
        }
        else{
            temp1 = list1;
            temp2 = list2;
        }

        

        while (temp2 != null)
        {
            if (temp1.next == null)
            {
                temp1.next = temp2;
                break;
            }

            if (temp1.next.val >= temp2.val)
            {
                ListNode nextnode = temp2.next;

                temp2.next = temp1.next;
                temp1.next = temp2;

                temp1 = temp2;
                temp2 = nextnode;
            }
            else
            {
                temp1 = temp1.next;
            }
        }

        return list1;
        }
}