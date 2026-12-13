namespace DataStructuresSimulator.BrowserSystem
{
    public class BrowserManager
    {
        private readonly BrowserStack _backStack = new BrowserStack();
        private readonly List<BrowserPage> _history = new List<BrowserPage>();

        public BrowserPage? CurrentPage { get; private set; }
        public IReadOnlyList<BrowserPage> History { get; }

        public BrowserManager()
        {
            History = _history.AsReadOnly();
        }

        public void OpenPage(string url, string? title = null)
        {
            BrowserPage page = new BrowserPage(url, title);

            if (CurrentPage != null)
            {
                _backStack.Push(CurrentPage);
            }

            CurrentPage = page;
            _history.Add(page);
        }

        public bool GoBack()
        {
            if (!_backStack.TryPop(out BrowserPage? previousPage))
            {
                return false;
            }

            CurrentPage = previousPage;
            return true;
        }
    }
}
