namespace DataStructuresSimulator.BrowserSystem
{
    public class BrowserManager
    {
        private readonly BrowserStack _backStack = new BrowserStack();

        public BrowserPage? CurrentPage { get; private set; }

        public void OpenPage(string url, string? title = null)
        {
            BrowserPage page = new BrowserPage(url, title);

            if (CurrentPage != null)
            {
                _backStack.Push(CurrentPage);
            }

            CurrentPage = page;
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
