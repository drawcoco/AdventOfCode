using System.Net;

namespace aoc._2026
{
    public class d2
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/2/input");

            string data = await response.Content.ReadAsStringAsync();
            data = String.Concat(data.SkipLast(1));

            string map = "roygbv";

            int counter = 0;
            int current = 0;

            foreach (var move in data)
            {
                int next = map.IndexOf(move);

                if (current < next)
                    counter += next-current;
                else
                    counter += 6 - (current - next);
                current = next;
            }
            Console.WriteLine(counter);
        }
    }
}
