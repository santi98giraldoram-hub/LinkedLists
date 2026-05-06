using System;
using System.Collections.Generic;
using System.Text;



namespace LinkedListsBackend
{
    

    namespace DoublyLinkedListLib
    {


        
            public class Node<T>
            {
                public T Data { get; set; }
                public Node<T> Next { get; set; }
                public Node<T> Prev { get; set; }

                public Node(T data)
                {
                    Data = data;
                    Next = null;
                    Prev = null;
                }
            }
        
        public class DoublyLinkedList<T> where T : IComparable<T>
        {
            private Node<T> head;
            private Node<T> tail;
            private int count;
            private bool ascending;

            public DoublyLinkedList()
            {
                head = null;
                tail = null;
                count = 0;
                ascending = true;
            }

            public int Count => count;

            public void Add(T data)
            {
                Node<T> newNode = new Node<T>(data);

                if (head == null)
                {
                    head = newNode;
                    tail = newNode;
                    count++;
                    return;
                }

                if (ascending)
                    InsertAscending(newNode);
                else
                    InsertDescending(newNode);

                count++;
            }

            private void InsertAscending(Node<T> newNode)
            {
                Node<T> current = head;

                while (current != null && current.Data.CompareTo(newNode.Data) <= 0)
                    current = current.Next;

                if (current == null)
                {
                    newNode.Prev = tail;
                    tail.Next = newNode;
                    tail = newNode;
                }
                else if (current == head)
                {
                    newNode.Next = head;
                    head.Prev = newNode;
                    head = newNode;
                }
                else
                {
                    newNode.Prev = current.Prev;
                    newNode.Next = current;
                    current.Prev.Next = newNode;
                    current.Prev = newNode;
                }
            }

            private void InsertDescending(Node<T> newNode)
            {
                Node<T> current = head;

                while (current != null && current.Data.CompareTo(newNode.Data) >= 0)
                    current = current.Next;

                if (current == null)
                {
                    newNode.Prev = tail;
                    tail.Next = newNode;
                    tail = newNode;
                }
                else if (current == head)
                {
                    newNode.Next = head;
                    head.Prev = newNode;
                    head = newNode;
                }
                else
                {
                    newNode.Prev = current.Prev;
                    newNode.Next = current;
                    current.Prev.Next = newNode;
                    current.Prev = newNode;
                }
            }

            public List<T> ShowForward()
            {
                List<T> result = new List<T>();
                Node<T> current = head;
                while (current != null)
                {
                    result.Add(current.Data);
                    current = current.Next;
                }
                return result;
            }

            public List<T> ShowBackward()
            {
                List<T> result = new List<T>();
                Node<T> current = tail;
                while (current != null)
                {
                    result.Add(current.Data);
                    current = current.Prev;
                }
                return result;
            }

            public void SortDescending()
            {
                if (head == null || head == tail) return;

                DoublyLinkedList<T> newList = new DoublyLinkedList<T>();
                newList.ascending = false;

                Node<T> current = head;
                while (current != null)
                {
                    newList.Add(current.Data);
                    current = current.Next;
                }

                head = newList.head;
                tail = newList.tail;
                ascending = false;
            }

            public List<T> GetModes()
            {
                if (head == null) return new List<T>();

                Dictionary<string, int> freq = new Dictionary<string, int>();
                Dictionary<string, T> keyMap = new Dictionary<string, T>();

                Node<T> current = head;
                while (current != null)
                {
                    string key = current.Data.ToString();
                    if (!freq.ContainsKey(key))
                    {
                        freq[key] = 0;
                        keyMap[key] = current.Data;
                    }
                    freq[key]++;
                    current = current.Next;
                }

                int maxFreq = 0;
                foreach (var kvp in freq)
                    if (kvp.Value > maxFreq) maxFreq = kvp.Value;

                List<T> modes = new List<T>();
                foreach (var kvp in freq)
                    if (kvp.Value == maxFreq)
                        modes.Add(keyMap[kvp.Key]);

                return modes;
            }

            public bool Exists(T data)
            {
                Node<T> current = head;
                while (current != null)
                {
                    if (current.Data.CompareTo(data) == 0) return true;
                    current = current.Next;
                }
                return false;
            }

            public bool RemoveFirst(T data)
            {
                Node<T> current = head;
                while (current != null)
                {
                    if (current.Data.CompareTo(data) == 0)
                    {
                        RemoveNode(current);
                        return true;
                    }
                    current = current.Next;
                }
                return false;
            }

            public int RemoveAll(T data)
            {
                int removed = 0;
                Node<T> current = head;
                while (current != null)
                {
                    Node<T> next = current.Next;
                    if (current.Data.CompareTo(data) == 0)
                    {
                        RemoveNode(current);
                        removed++;
                    }
                    current = next;
                }
                return removed;
            }

            private void RemoveNode(Node<T> node)
            {
                if (node == head && node == tail)
                {
                    head = null;
                    tail = null;
                }
                else if (node == head)
                {
                    head = head.Next;
                    head.Prev = null;
                }
                else if (node == tail)
                {
                    tail = tail.Prev;
                    tail.Next = null;
                }
                else
                {
                    node.Prev.Next = node.Next;
                    node.Next.Prev = node.Prev;
                }
                count--;
            }

            public Dictionary<string, int> GetFrequencies()
            {
                Dictionary<string, int> freq = new Dictionary<string, int>();
                Node<T> current = head;
                while (current != null)
                {
                    string key = current.Data.ToString();
                    if (!freq.ContainsKey(key)) freq[key] = 0;
                    freq[key]++;
                    current = current.Next;
                }
                return freq;
            }

            public bool IsEmpty() => head == null;
        }
    }
}
