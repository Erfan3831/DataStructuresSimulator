class PrintQueue
{
    private PrintRequest?[] requests = new PrintRequest?[5];
    private int count = 0;

    public bool Enqueue(PrintRequest request)
    {
        if (request == null || count == requests.Length)
        {
            return false;
        }

        int i = count;
        while (i > 0 && requests[i - 1]!.Priority < request.Priority)
        {
            requests[i] = requests[i - 1];
            i--;
        }

        requests[i] = request;
        count++;
        return true;
    }

    public PrintRequest? Dequeue()
    {
        if (count == 0)
            return null;

        PrintRequest? first = requests[0];
        for (int i = 0; i < count - 1; i++)
            requests[i] = requests[i + 1];

        count--;
        requests[count] = null;
        return first;
    }

    public PrintRequest? Peek()
    {
        if (count == 0)
            return null;

        return requests[0];
    }

    public bool IsEmpty()
    {
        return count == 0;
    }
}
