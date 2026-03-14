# 🌐 HTML Serializer

A lightweight HTML parser and CSS query engine built from scratch in C# with no external libraries.

## 📌 Overview

This project implements a full HTML parsing pipeline — fetching raw HTML from a URL, tokenizing it, building a DOM tree, and querying elements using CSS-style selectors.

> Built to deepen understanding of tree structures, BFS traversal, Regex parsing, and OOP design patterns in C#.

---

## ✨ Features

- **HTTP Fetching** — loads raw HTML from any URL asynchronously
- **HTML Tokenizer** — splits HTML into tags and text tokens using Regex
- **DOM Tree Builder** — constructs a parent/child element tree with attribute parsing
- **CSS Selector Engine** — supports tag, `#id`, and `.class` selectors with descendant chaining
- **Tree Traversal** — `Descendants()` (BFS) and `Ancestors()` iterator methods on any element
- **Self-closing tag support** — handles void elements like `<br>`, `<img>`, `<input>` correctly

---

## 🛠️ Tech Stack

- **Language:** C# / .NET 8
- **Libraries:** None (pure C# standard library only)
- **Patterns:** Singleton, Iterator (yield return), Extension Methods

---

## 📁 Project Structure

```
HtmlSerializer/
├── HtmlLoader.cs       # Async HTTP fetcher
├── HtmlParser.cs       # Tokenizer + DOM tree builder
├── HtmlElement.cs      # DOM node with Descendants() / Ancestors()
├── HtmlQuery.cs        # querySelector extension method
├── Selector.cs         # CSS selector parser (tag / #id / .class)
├── HtmlHelper.cs       # Singleton: loads valid HTML tags from JSON
├── HtmlTags.json       # All valid HTML tags
├── HtmlVoidTags.json   # Self-closing tags
└── Program.cs          # Entry point / demo
```

---

## 🚀 How to Run

```bash
git clone https://github.com/ch0533156857-collab/Html-Serializer.git
cd Html-Serializer
dotnet run
```

---

## 💡 Usage Example

```csharp
// Load HTML from URL
HtmlLoader loader = new HtmlLoader();
string html = await loader.LoadAsync("https://example.com");

// Parse into DOM tree
HtmlParser parser = new HtmlParser();
var tokens = parser.SplitToTags(html);
var root = parser.BuildTree(tokens);

// Query elements using CSS-style selector
var selector = Selector.FromString("div.article p");
var results = root.QuerySelector(selector);

foreach (var el in results)
    Console.WriteLine(el);
```

**Supported selector syntax:**

| Selector | Meaning |
|----------|---------|
| `div` | All `<div>` elements |
| `#main` | Element with `id="main"` |
| `.highlight` | Elements with class `highlight` |
| `div#main.card` | `<div>` with id `main` and class `card` |
| `div p` | All `<p>` descendants inside `<div>` |

---

## 🧠 Key Implementation Details

**BFS Tree Traversal** — `Descendants()` uses a Queue for breadth-first traversal:
```csharp
public IEnumerable<HtmlElement> Descendants()
{
    var queue = new Queue<HtmlElement>();
    queue.Enqueue(this);
    while (queue.Count > 0)
    {
        var current = queue.Dequeue();
        yield return current;
        foreach (var child in current.Children)
            queue.Enqueue(child);
    }
}
```

**Selector Chaining** — `Selector.FromString("div p span")` builds a linked chain of Selector nodes, enabling recursive descendant matching.
