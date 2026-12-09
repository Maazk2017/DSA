using System;
using System.Collections.Generic;
using System.Text;

namespace Stack_Basics
{
    public class Node
    {
        public int val;
        public Node next;
        public Node(int val)
        {
            this.val = val;
        }
    }

    public class MyStack
    {
        Node head;
        int len;

        public int Peek()
        {
            if (head == null) return -1;
            return head.val;
        }

        public int Pop() 
        {
            if (head == null) throw new InvalidOperationException("Stack Underflow Error");
            int temp = head.val; 
            head = head.next;
            len--;
            return temp;
        }

        public void Push(int val)
        {
            Node temp = new Node(val);
            temp.next = head;
            head = temp;
            len++;
        }

        public int Size()
        {
            return len;
        }

        public void Display()
        {
            Node cp = head;
            while(cp != null)
            {
                Console.Write(cp.val + " ");
                cp = cp.next;
            }
            Console.WriteLine(" ");
        }
    }
    internal class StackByLinkedList
    {

    }
}
