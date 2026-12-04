using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace aoc._2026
{
    public class d1
    {
        public static async Task exec(string secret)
        {
            var cookies = new CookieContainer();
            cookies.Add(
                new Uri("https://adventofcode.com"),
                new Cookie("session", secret)
            );
            var handler = new HttpClientHandler { CookieContainer = cookies, UseCookies = true };
            using var client = new HttpClient(handler);
            var response = await client.GetAsync("https://adventofcode.com/2026/day/1/input");

            string data = await response.Content.ReadAsStringAsync();
            List<string> ids = data.Split("\n").Where(e => !string.IsNullOrEmpty(e)).ToList();

            var commonIds = ids.GroupBy(e => e).Select(e => new {Id = e.Key, Count = e.Count()}).OrderBy(e => e.Count).Take(3).ToList();
            Console.WriteLine(commonIds[0] + "  " + commonIds[1] + "  " + commonIds[2]);
        }
    }
}
