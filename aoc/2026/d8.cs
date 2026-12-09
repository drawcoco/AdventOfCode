using System.Net;

namespace aoc._2026
{
    public class d8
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/8/input");

            string data = await response.Content.ReadAsStringAsync();
            var lines = data.Split("\n");
            string seed = lines[0].Split(" ")[1];
            long start = 100000000000000 + long.Parse(lines[1].Split(" ")[2]);
            long len = long.Parse(lines[2].Split(" ")[2]);

            for (long a = start - 1; a < start + len - 1; a++)
            {
                Console.Write(getchar(seed, a));
            }
        }

        public static char getchar(string seed, long index)
        {
            long seedLen = seed.Length;

            while (index >= seedLen)
            {
                long low = 1;
                long high = 1;

                while (seedLen + high * (high + 1) / 2 <= index)
                {
                    high *= 2;
                }

                while (low < high)
                {
                    long mid = (low + high) / 2;
                    if (seedLen + mid * (mid + 1) / 2 > index)
                        high = mid;
                    else
                        low = mid + 1;
                }

                long previousLen = seedLen + low * (low - 1) / 2;

                index = 2 * low - 2 - index + previousLen;
            }

            return seed[(int)index];
        }
    }
}
