using System;
using System.IO;
using System.Text.Json;

namespace lesson2
{
    public class HtmlHelper
    {
        private readonly static HtmlHelper _instance = new HtmlHelper("HtmlTags.json", "HtmlVoidTags.json");
        public static HtmlHelper Instance => _instance;
        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }

        private HtmlHelper(string HtmlTags, string HtmlVoidTags)
        {
            if (File.Exists(HtmlTags))
            {
                string allTagsJson = File.ReadAllText(HtmlTags);
                AllTags = JsonSerializer.Deserialize<string[]>(allTagsJson);
            }
            else
            {
                throw new FileNotFoundException("קובץ JSON של כל התגיות לא נמצא", HtmlTags);
            }

            if (File.Exists(HtmlVoidTags))
            {
                string selfClosingJson = File.ReadAllText(HtmlVoidTags);
                SelfClosingTags = JsonSerializer.Deserialize<string[]>(selfClosingJson);
            }
            else
            {
                throw new FileNotFoundException("קובץ JSON של התגיות ללא סגירה לא נמצא", HtmlVoidTags);
            }
        }
    }
}

