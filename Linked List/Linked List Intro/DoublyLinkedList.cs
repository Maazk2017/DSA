using System;
using System.Collections.Generic;
using System.Text;

namespace Linked_List_Basics
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode prev;

        public ListNode(int val)
        {
            this.val = val;
        }
    }
    public class DoublyLinkedList
    {
        public ListNode head;
        public ListNode tail;

        int size;

        public void AddAtHead(int val)
        {
            ListNode temp = new ListNode(val);

            if (head == null)
            {
                head = temp;
                tail = temp;
                size++;
                return;
            }

            temp.next = head;
            head.prev = temp;
            head = temp;
            size++;
        }

        public void AddAtTail(int val)
        {
            ListNode temp = new ListNode(val);
            if (tail == null)
            {
                head = temp;
                tail = temp;
                size++;
                return;
            }

            tail.next = temp;
            temp.prev = tail;
            tail = temp;
            size++;

        }

        public void Display()
        {
            ListNode cp = head;
            while (cp != null)
            {
                Console.Write(cp.val + " ");
                cp = cp.next;
            }
        }

        public void DisplayReverse() 
        {
            ListNode cp = tail;
            while (cp != null)
            {
                Console.Write(cp.val + " ");
                cp = cp.prev;
            }
        }

        public void DeleteAtHead()
        {
            if (head == null)
            {
                Console.WriteLine("Head is null");
                return;
            }
            if (size == 1)
            {
                head = tail = null;
                size--;
                return;
            }
            head = head.next;
            head.prev = null;
            size--;
        }

        public void DeleteAtTail()
        {
            if (tail == null)
            {
                Console.WriteLine("Tail is null");
                return;
            }
            if (size == 1)
            {
                head = tail = null;
                size--;
                return;
            }
            tail = tail.prev;
            tail.next = null;
            size--;
        }


        public void Insert(int idx, int val)
        {

            if (idx < 0 || idx > size)
            {
                Console.WriteLine("Invalid index!");
                return;
            }

            // Insert at head
            if (idx == 0)
            {
                AddAtHead(val);
                return;
            }

            // Insert at tail
            if (idx == size)
            {
                AddAtTail(val);
                return;
            }


            // Insert in middle
            ListNode temp = new ListNode(val);
            ListNode cp = head;

            int i = 0;
            while(cp != null)
            {
                if (i == idx-1)
                {
                    temp.next = cp.next;
                    temp.prev = cp;

                    if (cp.next != null)
                    {
                        cp.next.prev = temp;
                    }

                    cp.next = temp;
                    size++;
                    return;
                }
                i++;
                cp = cp.next;
            }
        }

        public void DeleteAtIndex(int idx)
        {
            if (idx < 0 || idx >= size)
            {
                Console.WriteLine("Invalid Index");
                return;
            }

            // Delete at tail

            if (idx == size - 1)
            {
                DeleteAtTail();
                return;
            }

            // Delete at head

            if (idx == 0)
            {
                DeleteAtHead();
                return;
            }

            // Delete at middle
            ListNode cp = head;
            int i = 0;
            while (cp != null)
            {
                if (i == idx - 1 && cp.next != null)
                {
                    ListNode toDelete = cp.next;
                    cp.next = toDelete.next;

                    if (toDelete.next != null)
                    {
                        toDelete.next.prev = cp;
                    }

                    size--;
                    return;
                }

                i++;
                cp = cp.next;
            }
        }
    }
}  
