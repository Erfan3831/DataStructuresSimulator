using System.Diagnostics.CodeAnalysis;

namespace DataStructuresSimulator.BrowserSystem
{
    internal class BrowserStack
    {
        private class Node
        {
            public BrowserPage Page { get; }
            public Node? Next { get; }

            public Node(BrowserPage page, Node? next)
            {
                Page = page;
                Next = next;
            }
        }

        private Node? _top;

        public void Push(BrowserPage page)
        {
            _top = new Node(page, _top);
        }

        public bool TryPop([NotNullWhen(true)] out BrowserPage? page)
        {
            if (_top == null)
            {
                page = null;
                return false;
            }

            page = _top.Page;
            _top = _top.Next;
            return true;
        }
    }
}
