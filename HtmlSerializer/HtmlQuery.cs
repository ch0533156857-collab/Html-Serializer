using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2
{
    public static class HtmlQuery
    {
        public static List<HtmlElement> QuerySelector(this HtmlElement root, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindElementsBySelector(root, selector, results);
            return results.ToList();
        }

        private static void FindElementsBySelector(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            foreach (var descendant in element.Descendants())
            {
                if (MatchesSelector(descendant, selector))
                    results.Add(descendant);
            }

            if (selector.Child != null)
            {
                foreach (var child in element.Children)
                    FindElementsBySelector(child, selector.Child, results);
            }
        }

        private static bool MatchesSelector(HtmlElement el, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) && el.Name != selector.TagName)
                return false;
            if (!string.IsNullOrEmpty(selector.Id) && el.Id != selector.Id)
                return false;
            foreach (var cls in selector.Classes)
            {
                if (!el.Classes.Contains(cls))
                    return false;
            }
            return true;
        }
    }
}
