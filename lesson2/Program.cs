
using System;
using System.Threading.Tasks;

namespace lesson2
{
    class Program
    {
        static async Task Main(string[] args)
        {
            HtmlLoader loader = new HtmlLoader();
            HtmlParser parser = new HtmlParser();

            string url = "https://www.d.co.il/80181547/30540/"; 
            string html = await loader.LoadAsync(url);

            var tokens = parser.SplitToTags(html);
            var root = parser.BuildTree(tokens);

            Console.WriteLine("HTML tree:");
            foreach (var child in root.Children)
                PrintTree(child, 0);

            var selector = Selector.FromString("div#myid.myclass");
            var matches = root.QuerySelector(selector);

            Console.WriteLine($"\nFound {matches.Count} elements matching the selector:");
            foreach (var el in matches)
                Console.WriteLine(el);
        }

        static void PrintTree(HtmlElement element, int indent)
        {
            Console.WriteLine($"{new string(' ', indent * 2)}{element}");
            foreach (var child in element.Children)
                PrintTree(child, indent + 1);
        }
    }
}
