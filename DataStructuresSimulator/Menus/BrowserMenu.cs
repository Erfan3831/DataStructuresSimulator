
using System;
using DataStructuresSimulator.BrowserSystem;

namespace DataStructuresSimulator.Menus
{
    public class BrowserMenu
    {
        private readonly BrowserManager _browserManager;

        public BrowserMenu(BrowserManager browserManager)
        {
            _browserManager = browserManager;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("=== BROWSER MANAGEMENT ===");
                Console.WriteLine("1. Open New Page");
                Console.WriteLine("2. Go Back");
                Console.WriteLine("3. Show History");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter URL: ");
                        string? url = Console.ReadLine();

                        Console.Write("Enter Title: ");
                        string? title = Console.ReadLine();

                        try
                        {
                            _browserManager.OpenPage(url!, title);
                            Console.WriteLine("Page opened successfully.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 2:
                        if (_browserManager.GoBack())
                        {
                            Console.WriteLine(
                                $"Back to: {_browserManager.CurrentPage?.Title}");
                        }
                        else
                        {
                            Console.WriteLine("No previous page available.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n=== Browser History ===");

                        foreach (BrowserPage page in _browserManager.History)
                        {
                            Console.WriteLine($"{page.Title} - {page.Url}");
                        }

                        if (_browserManager.History.Count == 0)
                        {
                            Console.WriteLine("History is empty.");
                        }
                        break;

                    case 0:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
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
