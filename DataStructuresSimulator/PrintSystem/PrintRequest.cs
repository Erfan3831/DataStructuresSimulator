class PrintRequest
{
    public string FileName { get; set; }
    public int Pages { get; set; }
    public DateTime SubmitTime { get; set; }
    public int Priority { get; set; }

    public PrintRequest(string fileName, int pages, int priority = 0)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is empty");
        if (pages <= 0)
            throw new ArgumentException("Pages must be positive");
        if (priority < 0)
            throw new ArgumentException("Priority cannot be negative");

        FileName = fileName;
        Pages = pages;
        Priority = priority;
        SubmitTime = DateTime.Now;
    }
}
