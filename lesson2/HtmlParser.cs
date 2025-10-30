using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace lesson2
{
    public class HtmlParser
    {
        public List<string> SplitToTags(string html)
        {
            var regex = new Regex(@"<[^>]+>|[^<]+");
            var matches = regex.Matches(html);
            List<string> tokens = new List<string>();

            foreach (Match match in matches)
            {
                string value = match.Value.Trim();
                if (!string.IsNullOrEmpty(value))
                    tokens.Add(value);
            }
            return tokens;
        }

        public HtmlElement BuildTree(List<string> tokens)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement current = root;

            foreach (var token in tokens)
            {
                string trimmed = token.Trim();

                if (trimmed.ToLower() == "html/")
                    break;

                if (trimmed.StartsWith("</"))
                {
                    current = current.Parent ?? root;
                    continue;
                }

                var tagMatch = Regex.Match(trimmed, @"^<(\w+)(.*?)>?$");
                if (tagMatch.Success)
                {
                    string tagName = tagMatch.Groups[1].Value;
                    string rest = tagMatch.Groups[2].Value;

                    if (HtmlHelper.Instance.AllTags.Contains(tagName))
                    {
                        var newElement = new HtmlElement
                        {
                            Name = tagName,
                            Parent = current
                        };

                        ParseAttributes(rest, newElement);

                        bool selfClosing = rest.EndsWith("/") || HtmlHelper.Instance.SelfClosingTags.Contains(tagName);

                        current.Children.Add(newElement);
                        if (!selfClosing)
                            current = newElement;

                        continue;
                    }
                }

                current.InnerHtml += (string.IsNullOrEmpty(current.InnerHtml) ? "" : " ") + trimmed;
            }

            return root;
        }

        private void ParseAttributes(string attrString, HtmlElement element)
        {
            if (string.IsNullOrWhiteSpace(attrString))
                return;

            var regex = new Regex(@"(\w+)=[""']?([^""'\s>]+)[""']?");
            var matches = regex.Matches(attrString);

            foreach (Match match in matches)
            {
                string attrName = match.Groups[1].Value;
                string attrValue = match.Groups[2].Value;

                element.Attributes[attrName] = attrValue;

                if (attrName.ToLower() == "class")
                    element.Classes = new List<string>(attrValue.Split(' '));

                if (attrName.ToLower() == "id")
                    element.Id = attrValue;
            }
        }
    }
}
