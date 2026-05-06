
using LinkedListsBackend.DoublyLinkedListLib;
using System;
using System.Collections.Generic;

namespace DoublyLinkedListApp
{
    class Program
    {
        static DoublyLinkedList<string> list = new DoublyLinkedList<string>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int option = -1;

            do
            {
                PrintMenu();
                Console.Write("Select an option: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out option))
                {
                    Console.WriteLine("Invalid input. Press Enter to continue...");
                    Console.ReadLine();
                    continue;
                }

                Console.Clear();

                switch (option)
                {
                    case 1: HandleAdd(); break;
                    case 2: HandleShowForward(); break;
                    case 3: HandleShowBackward(); break;
                    case 4: HandleSortDescending(); break;
                    case 5: HandleModes(); break;
                    case 6: HandleChart(); break;
                    case 7: HandleExists(); break;
                    case 8: HandleRemoveFirst(); break;
                    case 9: HandleRemoveAll(); break;
                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                if (option != 0)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    Console.Clear();
                }

            } while (option != 0);
        }

        static void PrintMenu()
        {
            Console.WriteLine("Linked Lists");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Show forward");
            Console.WriteLine("3. Show backward");
            Console.WriteLine("4. Sort descending");
            Console.WriteLine("5. Show mode(s)");
            Console.WriteLine("6. Show chart");
            Console.WriteLine("7. Exists");
            Console.WriteLine("8. Remove first occurrence");
            Console.WriteLine("9. Remove all occurrences");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
        }

        static void HandleAdd()
        {
            Console.Write("Enter value to add: ");
            string value = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Value cannot be empty.");
                return;
            }

            list.Add(value);
            Console.WriteLine($"'{value}' added successfully.");
            Console.Write("Forward list: ");
            PrintList(list.ShowForward());
        }

        static void HandleShowForward()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.Write("Forward: ");
            PrintList(list.ShowForward());
        }

        static void HandleShowBackward()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.Write("Backward: ");
            PrintList(list.ShowBackward());
        }

        static void HandleSortDescending()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            list.SortDescending();
            Console.WriteLine("List sorted in descending order.");
            Console.Write("Result: ");
            PrintList(list.ShowForward());
        }

        static void HandleModes()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            List<string> modes = list.GetModes();

            if (modes.Count == 1)
            {
                Console.WriteLine($"Mode: {modes[0]}");
            }
            else
            {
                Console.Write("Modes: ");
                PrintList(modes);
            }
        }

        static void HandleChart()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Dictionary<string, int> freq = list.GetFrequencies();

            foreach (var kvp in freq)
            {
                string bars = new string('*', kvp.Value);
                Console.WriteLine($"{kvp.Key} {bars}");
            }
        }

        static void HandleExists()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.Write("Enter value to search: ");
            string value = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Value cannot be empty.");
                return;
            }

            bool found = list.Exists(value);
            Console.WriteLine(found
                ? $"'{value}' EXISTS in the list."
                : $"'{value}' does NOT exist in the list.");
        }

        static void HandleRemoveFirst()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.Write("Enter value to remove (first occurrence): ");
            string value = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Value cannot be empty.");
                return;
            }

            bool removed = list.RemoveFirst(value);
            Console.WriteLine(removed
                ? $"First occurrence of '{value}' removed."
                : $"'{value}' not found in the list.");

            if (!list.IsEmpty())
            {
                Console.Write("List: ");
                PrintList(list.ShowForward());
            }
            else
            {
                Console.WriteLine("The list is now empty.");
            }
        }

        static void HandleRemoveAll()
        {
            if (list.IsEmpty())
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.Write("Enter value to remove (all occurrences): ");
            string value = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Value cannot be empty.");
                return;
            }

            int count = list.RemoveAll(value);

            if (count == 0)
                Console.WriteLine($"'{value}' not found in the list.");
            else
                Console.WriteLine($"Removed {count} occurrence(s) of '{value}'.");

            if (!list.IsEmpty())
            {
                Console.Write("List: ");
                PrintList(list.ShowForward());
            }
            else
            {
                Console.WriteLine("The list is now empty.");
            }
        }

        static void PrintList(List<string> items)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("(empty)");
                return;
            }
            Console.WriteLine(string.Join(" <-> ", items));
        }
    }
}