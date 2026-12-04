
using System.Net;

namespace aoc._2026
{
    public class d4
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/4/input");

            string data = await response.Content.ReadAsStringAsync();
            List<string> barcodes = data.Split("\n").ToList();

            int counter = 0;
            foreach (string barcode in barcodes)
            {
                Console.WriteLine("----    " + barcode);

                int minRange = barcode.Split().Distinct().Where(e => e != "?").Count();
                int maxRange = barcode.Length + 1;

                for (int a = minRange; a < maxRange; a++)
                {
                    bool working = true;
                    var key = Enumerable.Repeat('?', a).ToList();

                    for (int b = 0; b < barcode.Length; b++)
                    {
                        if (barcode[b] == '?')
                            continue;
                        if (barcode[b] == key[b % a])
                            continue;
                        if (key[b % a] == '?')
                        {
                            key[b % a] = barcode[b];
                            continue;
                        }
                        working = false;
                        break;
                    }

                    if (working)
                    {
                        Console.WriteLine(String.Concat(key));

                        counter += a;
                        break;
                    }
                }
            }

            Console.WriteLine(counter);
        }
    }
}