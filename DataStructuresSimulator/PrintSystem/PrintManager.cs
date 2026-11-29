using System;
using System.Collections.Generic;

namespace DataStructuresSimulator.PrintSystem
{
    public class PrintManager
    {
        // Print queue instance
        private readonly PrintQueue _printQueue;

        // Constructor
        public PrintManager()
        {
            _printQueue = new PrintQueue();
        }
        public void AddPrintRequest(
        string fileName,
        int pageCount,
        PrintPriority priority = PrintPriority.Normal)
        {
            PrintRequest request = new PrintRequest(
                fileName,
                pageCount,
                priority
            );

            _printQueue.Enqueue(request);
        }
        public void DisplayPrintQueue()
        {
            List<PrintRequest> requests = _printQueue.GetAllRequests();

            if (requests.Count == 0)
            {
                Console.WriteLine("Print queue is empty.");
                return;
            }

            Console.WriteLine("\n--- Print Queue ---");

            foreach (PrintRequest request in requests)
            {
                Console.WriteLine(request);
            }
        }
        public void ProcessNextPrint()
        {
            if (_printQueue.IsEmpty())
            {
                Console.WriteLine("Print queue is empty.");
                return;
            }

            PrintRequest request = _printQueue.Dequeue();

            Console.WriteLine("\n--- Printing File ---");
            Console.WriteLine($"File Name: {request.FileName}");
            Console.WriteLine($"Page Count: {request.PageCount}");
            Console.WriteLine($"Priority: {request.Priority}");
            Console.WriteLine("Printing completed successfully!");
        }
        public int GetPendingCount()
        {
            return _printQueue.Count;
        }
        public void ClearPrintQueue()
        {
            _printQueue.Clear();

            Console.WriteLine("Print queue cleared successfully.");
        }
    }
}
