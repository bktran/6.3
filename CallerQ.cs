using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6._3
{
    internal class Caller 
    {
        public string Name { get; set; }
        public string Phone { get; set; }

        public Caller(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }
    internal class Node
    {
        public Caller data;
        public Node next;

        public Node(Caller data)
        { 
            this.data = data;
            next = null;
        }
    }


    class CallerQ 
    {
        public Node head = null;
        public Node tail = null;
        public int size = 0;

        public bool IsEmpty()
        {
            return size == 0;
        }

        public void EnqueueCaller(Caller caller)
        {
            Node newNode = new Node(caller);
            if (IsEmpty())
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.next = newNode;
                tail = newNode;
            }
            size++;
        }

        public Caller? DequeueCaller()
        { 

            if (IsEmpty())
            {
                Console.WriteLine("Empty Q");
                return null;
            }
            Node temp = head;
            Caller caller = temp.data;
            head = temp.next;
            size--;
            if (head == null)
            {
                tail = null;
            }
            return caller;
        }

        public void DisplayCallerQ()
        {
            Node temp = head;
            int position = 1;
            if (IsEmpty())
            {
                Console.WriteLine("Empty Q");
                return;
            }
            while (temp != null)
            {
                Console.WriteLine($"Position in line : {position}");
                Console.WriteLine($"Name: {temp.data.Name}");
                Console.WriteLine($"Phone: {temp.data.Phone}");
                Console.WriteLine();
                position++;
                temp = temp.next;
            }
        }
    }
}
