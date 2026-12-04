PrintQueue queue = new PrintQueue();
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
    else if (command == "PRINT" && parts.Length == 3)
    {
        if (!int.TryParse(parts[2], out int pages) || pages <= 0)
        {
            Console.WriteLine("Invalid number of pages");
            continue;
        }

        PrintRequest request = new PrintRequest(parts[1], pages);
        if (queue.Enqueue(request))
        {
            Console.WriteLine($"Added {request.FileName} to print queue");
        }
        else
        {
            Console.WriteLine("Queue is full");
        }
    }
    else if (command == "PROCESS" && parts.Length == 1)
    {
        PrintRequest? result = queue.Dequeue();
        if (result == null)
        {
            Console.WriteLine("Queue is empty");
        }
        else
        {
            Console.WriteLine($"Printing {result.FileName}...");
        }
    }
    else
    {
        Console.WriteLine("Unknown command");
    }
}
