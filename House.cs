using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._1._1
{
    public class House
    {
        public int HouseNumber { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }

        public House(int number, string address, string type)
        {
            HouseNumber = number;
            Address = address;
            Type = type;
        }

        public void Display()
        {
            Console.WriteLine("House Number: " + HouseNumber);
            Console.WriteLine("Address: " + Address);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine();
        }
    }
}
