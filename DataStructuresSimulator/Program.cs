// See https://aka.ms/new-console-template for more information
using DataStructuresSimulator.PrintSystem;

// Create first print request
PrintRequest request1 = new PrintRequest(
    "report.pdf",
    25,
    PrintPriority.High
);

// Create second print request
PrintRequest request2 = new PrintRequest(
    "document.pdf",
    10
);

// Display requests
Console.WriteLine(request1);
Console.WriteLine(request2);
