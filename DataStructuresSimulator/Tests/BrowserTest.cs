
using System;
using DataStructuresSimulator.BrowserSystem;

namespace DataStructuresSimulator.Tests
{
    public class BrowserTest
    {
        public static void Run()
        {
            BrowserManager browser = new BrowserManager();

            Console.WriteLine("=== Opening Pages ===");

            browser.OpenPage("google.com", "Google");
            browser.OpenPage("wikipedia.org", "Wikipedia");
            browser.OpenPage("youtube.com", "YouTube");

            Console.WriteLine(
                $"Current Page: {browser.CurrentPage?.Title}");

            Console.WriteLine(
                $"History Count: {browser.History.Count}");

            Console.WriteLine("\n=== Browser History ===");

            foreach (BrowserPage page in browser.History)
            {
                Console.WriteLine(
                    $"{page.Title} - {page.Url}");
            }

            Console.WriteLine("\n=== Going Back ===");

            browser.GoBack();

            Console.WriteLine(
                $"Current Page: {browser.CurrentPage?.Title}");

            browser.GoBack();

            Console.WriteLine(
                $"Current Page: {browser.CurrentPage?.Title}");

            Console.WriteLine("\n=== Testing Empty Stack ===");

            bool result = browser.GoBack();

            Console.WriteLine(
                result
                    ? "Unexpected success"
                    : "No previous page available.");

            Console.WriteLine("\n=== Final History Count ===");

            Console.WriteLine(browser.History.Count);
        }
    }
}
