namespace DataStructuresSimulator.BrowserSystem
{
    public class BrowserPage
    {
        public string Url { get; }
        public string Title { get; }

        public BrowserPage(string url, string? title = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            Url = url.Trim();
            Title = string.IsNullOrWhiteSpace(title) ? Url : title.Trim();
        }
    }
}
