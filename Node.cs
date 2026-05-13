using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6._1
{
    class House
    {
        public int HouseNumber {  get; set; }
        public string Address { get; set; }
        public HouseType Type { get; set; }
        public enum HouseType //can move enum outside of class if other classes need to use it.
        { //but this is a one class program and I already typed it here so here it stays....
            Ranch = 0,
            Colonial,
            Bungalow,
            Cottage
        }
    }
    internal class Node
    {
        public House Data { get; set; }
        public Node next; //pointer to the next node in the linked list
        public Node (int val, string address, House.HouseType type)
        {
            Data = new House { HouseNumber = val, Address = address, Type = type };
            next = null; // pointer starts as null
        }

    }
    class LinkedList
    {
        private Node head;
        private Node tail;
        private int size;
        public int Size { get { return size; } } // does not allow client code to change the size, only read it
        public LinkedList() // constructor
        {
            this.head = null;
            this.tail = null;
            this.size = 0;
        }
        //helper method, check if list is empty
        public bool IsEmpty()
        {
            return this.size == 0; // if size is 0, list is empty
        }
        public void AddFirst(int val, string address, House.HouseType type)
        {
            Node newNode = new Node(val, address, type); // create new node with the given value
            if (IsEmpty())
            {
                head = tail = newNode; // if list is empty, new node becomes both head and tail
            }
            else
            {
                newNode.next = head; // point new node to current head
                head = newNode; // update head to new node
            }
            size++; // increment size of the list
        }
        public void AddLast(int val, string address, House.HouseType type)
        {
            Node newNode = new Node(val, address, type); // create new node with the given value
            if (IsEmpty())
            {
                head = tail = newNode; // if list is empty, new node becomes both head and tail
            }
            else
            {
                tail.next = newNode; // point current tail to new node
                tail = newNode; // update tail to new node
            }
            size++; // increment size of the list
        }
        public void Display() //printing contents
        {
            Node current = head; //Start at the head
            if (IsEmpty())
            {
                Console.WriteLine("List is empty.");
                return;
            }
            else
            {
                while (current != null)
                {
                    Console.WriteLine($"House Number: {current.Data.HouseNumber}, Address: {current.Data.Address}, Type: {current.Data.Type}");
                    current = current.next;
                }
            }
        }
        public void HouseSearch(int val)
        {
            Node current = head; //Start at the head
            if (IsEmpty())
            {
                Console.WriteLine("List is empty.");
            }
            while (current != null)
            {
                if (current.Data.HouseNumber == val)
                {
                    Console.WriteLine($"House Number: {current.Data.HouseNumber}, Address: {current.Data.Address}, Type: {current.Data.Type}");
                    return; // Exit the method once the house is found
                }
                current = current.next; //move to the next node
            }
            Console.WriteLine("House not found.");
        }
    }
}
