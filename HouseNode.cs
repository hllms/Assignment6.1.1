using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._1._1
{
        public class HouseNode
        {
            public House Data { get; set; }
            public HouseNode Next { get; set; }

            public HouseNode(House data)
            {
                Data = data;
                Next = null;  // next is null until we connect another node
            }
        }

        public class HouseLinkedList
        {
            private HouseNode head;

            public HouseLinkedList()
            {
                head = null;
            }

            // Add to the end of the list
            public void AddHouse(House newHouse)
            {
                HouseNode newNode = new HouseNode(newHouse);

                if (head == null)
                {
                    head = newNode;
                    return;
                }

                HouseNode current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }

            // Search by house number
            public House SearchHouse(int houseNumber)
            {
                HouseNode current = head;
                while (current != null)
                {
                    if (current.Data.HouseNumber == houseNumber)
                    {
                        return current.Data;
                    }
                    current = current.Next;
                }
                return null; // not found
            }

            // Display all houses
            public void DisplayAll()
            {
                HouseNode current = head;
                while (current != null)
                {
                    current.Data.Display();
                    current = current.Next;
                }
            }
        }
    }

