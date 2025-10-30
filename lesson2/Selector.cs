using System;
using System.Collections.Generic;

namespace lesson2
{
    public class Selector
    {
        public string TagName { get; set; } = null;
        public string Id { get; set; } = null;
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; } = null;
        public Selector Child { get; set; } = null;

        public static Selector FromString(string query)
        {
            string[] levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();
            Selector current = root;

            foreach (var level in levels)
            {
                string temp = level;
                Selector newSelector = new Selector();

                var idParts = temp.Split('#', 2);
                if (idParts.Length > 1)
                {
                    newSelector.Id = idParts[1].Split('.')[0]; // רק עד הנקודה הראשונה אם קיימת
                }
                temp = idParts[0];

                var classParts = temp.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (classParts.Length > 0)
                {
                    if (!string.IsNullOrEmpty(classParts[0]) && HtmlHelper.Instance.AllTags.Contains(classParts[0]))
                        newSelector.TagName = classParts[0];

                    for (int i = 1; i < classParts.Length; i++)
                        newSelector.Classes.Add(classParts[i]);
                }
                current.Child = newSelector;
                newSelector.Parent = current;
                current = newSelector;
            }
            return root.Child; 
        }


    }
}
