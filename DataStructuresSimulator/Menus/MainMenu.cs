using DataStructuresSimulator.BrowserSystem;
using DataStructuresSimulator.PrintSystem;

using System;


namespace DataStructuresSimulator.Menus
{
    public class MainMenu
    {
        private readonly PrintManager _printManager;
        private readonly BrowserManager _browserManager;

        public MainMenu(
            PrintManager printManager,
            BrowserManager browserManager)
        {
            _printManager = printManager;
            _browserManager = browserManager;
        }

        private int ShowMenu()
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("     DATA STRUCTURES SIMULATOR");
            Console.WriteLine("================================");

            Console.WriteLine("1. Print Management");
            Console.WriteLine("2. Browser History");
            Console.WriteLine("0. Exit");

            Console.WriteLine("================================");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                return choice;
            }

            return -1;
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
                        {
                            PrintMenu printMenu =
                                new PrintMenu(_printManager);

                            printMenu.Run();
                            break;
                        }

                    case 2:
                        {
                            BrowserMenu browserMenu =
                                new BrowserMenu(_browserManager);

                            browserMenu.Run();
                            break;
                        }

                    case 0:
                        isRunning = false;
                        Console.WriteLine(
                            "Thank you for using the simulator!"
                        );
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid choice. Please try again."
                        );
                        break;
                }

                if (isRunning)
                {
                    Console.WriteLine(
                        "\nPress any key to return to Main Menu..."
                    );

                    Console.ReadKey();
                }
            }
        }
    }
}
