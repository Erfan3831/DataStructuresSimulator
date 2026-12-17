using System;



namespace DataStructuresSimulator.PrintSystem
{
    public class PrintQueue
    {
        // Node class for Linked List
        private class Node
        {
            public PrintRequest Data { get; }

            public Node? Next { get; set; }

            public Node(PrintRequest data)
            {
                Data = data;
                Next = null;
            }
        }

        // Queue pointers
        private Node? head;
        private Node? tail;

        // Number of requests
        public int Count { get; private set; }

        // Check whether the queue is empty
        public bool IsEmpty()
        {
            return head == null;
        }

        // Add a request based on its priority
        public void Enqueue(PrintRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            Node newNode = new Node(request);

            // Case 1: Queue is empty
            if (head == null)
            {
                head = tail = newNode;
            }
            // Case 2: New request has higher priority
            else if (request.Priority > head.Data.Priority)
            {
                newNode.Next = head;
                head = newNode;
            }
            // Case 3: Insert in the correct position
            else
            {
                Node current = head;

                // Keep requests with equal priority before the new request
                while (current.Next != null &&
                       current.Next.Data.Priority >= request.Priority)
                {
                    current = current.Next;
                }

                newNode.Next = current.Next;
                current.Next = newNode;

                // Update tail if inserted at the end
                if (newNode.Next == null)
                {
                    tail = newNode;
                }
            }

            Count++;
        }

        // Remove and return the first request
        public PrintRequest Dequeue()
        {
            if (head == null)
            {
                throw new InvalidOperationException(
                    "Cannot dequeue from an empty queue.");
            }

            PrintRequest request = head.Data;

            head = head.Next;

            Count--;

            if (head == null)
            {
                tail = null;
            }

            return request;
        }

        // Return the first request without removing it
        public PrintRequest Peek()
        {
            if (head == null)
            {
                throw new InvalidOperationException(
                    "Cannot peek an empty queue.");
            }

            return head.Data;
        }

        // Return all requests in processing order
        public List<PrintRequest> GetAllRequests()
        {

            List<PrintRequest> requests = new List<PrintRequest>();

            Node? current = head;

            while (current != null)
            {
                requests.Add(current.Data);
                current = current.Next;
            }

            return requests;
        }

        // Remove all requests from the queue
        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }
    }
}
