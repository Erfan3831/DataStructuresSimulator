class PrintRequest
{
    public string FileName { get; set; }
    public int Pages { get; set; }
    public DateTime SubmitTime { get; set; }

    public PrintRequest(string fileName, int pages)
    {
        FileName = fileName;
        Pages = pages;
        SubmitTime = DateTime.Now;
    }
}