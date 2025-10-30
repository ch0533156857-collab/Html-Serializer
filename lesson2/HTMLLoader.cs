using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace lesson2
{
    public class HtmlLoader
    {
        public async Task<string> LoadAsync(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string html = await response.Content.ReadAsStringAsync();
                return html;
            }
        }
    }
}







