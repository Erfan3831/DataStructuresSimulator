using DataStructuresSimulator.PrintSystem;
using System;


namespace DataStructuresSimulator.Menus
{
    public class PrintMenu
    {
        private readonly PrintManager _manager;

        public PrintMenu(PrintManager manager)
        {
            _manager = manager;
        }
        public int ShowMenu()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       PRINT MANAGEMENT");
            Console.WriteLine("================================");

            Console.WriteLine("1. Add Print Request");
            Console.WriteLine("2. Display Print Queue");
            Console.WriteLine("3. Process Next Print");
            Console.WriteLine("4. Show Pending Requests");
            Console.WriteLine("5. Clear Print Queue");
            Console.WriteLine("0. Back to Main Menu");

            Console.WriteLine("================================");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                return choice;
            }

            return -1;
        }
        private void AddPrintRequest()
        {
            Console.WriteLine("\n--- Add Print Request ---");

            Console.Write("Enter file name: ");
            string? fileName = Console.ReadLine();

            Console.Write("Enter page count: ");

            if (!int.TryParse(Console.ReadLine(), out int pageCount) ||
                pageCount <= 0)
            {
                Console.WriteLine("Invalid page count.");
                return;
            }

            Console.WriteLine("\nSelect Priority:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Normal");
            Console.WriteLine("3. High");

            Console.Write("Enter priority: ");

            if (!int.TryParse(Console.ReadLine(), out int priorityChoice) ||
                priorityChoice < 1 || priorityChoice > 3)
            {
                Console.WriteLine("Invalid priority.");
                return;
            }

            PrintPriority priority = (PrintPriority)priorityChoice;

            try
            {
                _manager.AddPrintRequest(fileName!, pageCount, priority);

                Console.WriteLine("Print request added successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                int choice = ShowMenu();

                switch (choice)
                {
                    case 1:
                        AddPrintRequest();
                        break;
                    case 2:
                        _manager.DisplayPrintQueue();
                        break;

                    case 3:
                        _manager.ProcessNextPrint();
                        break;

                    case 4:
                        Console.WriteLine(
                            $"Pending Requests: {_manager.GetPendingCount()}"
                        );
                        break;

                    case 5:
                        _manager.ClearPrintQueue();
                        break;

                    case 0:
                        isRunning = false;
                        Console.WriteLine("Returning to Main Menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (isRunning)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}
