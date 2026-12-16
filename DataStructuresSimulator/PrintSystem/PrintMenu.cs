static class PrintMenu
{
    static PrintQueue queue = new PrintQueue();

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("Enter command (PRINT / PROCESS / EXIT):");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                continue;

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToUpper();

            if (command == "EXIT")
            {
                break;
            }
            else if (command == "PRINT" && (parts.Length == 3 || parts.Length == 4))
            {
                if (!int.TryParse(parts[2], out int pages) || pages <= 0)
                {
                    Console.WriteLine("Invalid number of pages");
                    continue;
                }

                int priority = 0;
                if (parts.Length == 4 && (!int.TryParse(parts[3], out priority) || priority < 0))
                {
                    Console.WriteLine("Invalid priority");
                    continue;
                }

                PrintRequest request = new PrintRequest(parts[1], pages, priority);
                if (queue.Enqueue(request))
                    Console.WriteLine($"Added {request.FileName} to print queue");
                else
                    Console.WriteLine("Queue is full");
            }
            else if (command == "PRINT")
            {
                Console.WriteLine("Usage: PRINT <fileName> <pages> [priority]");
            }
            else if (command == "PROCESS")
            {
                PrintRequest? result = queue.Dequeue();
                if (result == null)
                    Console.WriteLine("Queue is empty");
                else
                    Console.WriteLine($"Printing {result.FileName}...");
            }
            else
            {
                Console.WriteLine("Unknown command");
            }
        }
    }
}
