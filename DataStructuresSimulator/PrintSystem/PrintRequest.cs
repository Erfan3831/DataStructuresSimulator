using System;


namespace DataStructuresSimulator.PrintSystem
{
    // Defines the priority of a print request
    public enum PrintPriority
    {
        Low = 1,
        Normal = 2,
        High = 3
    }

    public class PrintRequest
    {
        // Properties
        public string FileName { get; private set; }

        public int PageCount { get; private set; }

        public DateTime SubmittedAt { get; private set; }

        public PrintPriority Priority { get; private set; }

        // Constructor
        public PrintRequest(
            string fileName,
            int pageCount,
            PrintPriority priority = PrintPriority.Normal)
        {
            // Validate file name
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException(
                    "File name cannot be empty.",
                    nameof(fileName));
            }

            // Validate page count
            if (pageCount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageCount),
                    "Page count must be greater than zero.");
            }

            // Validate priority
            if (!Enum.IsDefined(typeof(PrintPriority), priority))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(priority),
                    "Invalid print priority.");
            }

            FileName = fileName;
            PageCount = pageCount;
            SubmittedAt = DateTime.Now;
            Priority = priority;
        }

        // Display request information
        public override string ToString()
        {
            return $"File: {FileName} | " +
                   $"Pages: {PageCount} | " +
                   $"Submitted: {SubmittedAt:yyyy-MM-dd HH:mm:ss} | " +
                   $"Priority: {Priority}";
        }
    }
}
