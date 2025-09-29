namespace Assignment6._1._1

    {
        class Program
        {
            static void Main(string[] args)
            {
                HouseLinkedList houses = new HouseLinkedList();

                // Add some houses
                houses.AddHouse(new House(101, "123 Maple St", "Ranch"));
                houses.AddHouse(new House(102, "456 Oak Ave", "Colonial"));
                houses.AddHouse(new House(103, "789 Pine Rd", "Split-Level"));

                Console.WriteLine("All houses in the list:\n");
                houses.DisplayAll();

                Console.Write("Enter a house number to search: ");
                int searchNumber;
                if (int.TryParse(Console.ReadLine(), out searchNumber))
                {
                    House found = houses.SearchHouse(searchNumber);
                    if (found != null)
                    {
                        Console.WriteLine("\nHouse found:");
                        found.Display();
                    }
                    else
                    {
                        Console.WriteLine("\nHouse not found.");
                    }
                }

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }

