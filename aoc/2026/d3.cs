using System.Net;

namespace aoc._2026
{
    public class Point : IEquatable<Point>
    {
        public ushort X;
        public ushort Y; 

        private int _hashCode;
        public Point(ushort x, ushort y)
        {
            X = x;
            Y = y;
            _hashCode = x << 16 | y;
        }

        public override int GetHashCode()
        {
            return _hashCode;
        }

        public override bool Equals(object? obj)
        {
            return obj is Point && Equals((Point)obj);
        }

        public bool Equals(Point? other)
        {
            return _hashCode == other?._hashCode;
        }
    }

    public static class d3
    {
        public static async Task exec()
        {
            #region secret
            string secret = "";
            #endregion secret

            var cookies = new CookieContainer();
            cookies.Add(
                new Uri("https://adventofcode.com"),
                new Cookie("session", secret)
            );
            var handler = new HttpClientHandler { CookieContainer = cookies, UseCookies = true };
            using var client = new HttpClient(handler);
            var response = await client.GetAsync("https://adventofcode.com/2026/day/3/input");

            string data = await response.Content.ReadAsStringAsync();
            List<string> lines = data.Split("\n").ToList();

            int X = lines.Count() - 1;
            int Y = lines[0].Count();

            HashSet<Point> points = new();
            for (ushort x = 0; x < X; x++)
                for (ushort y = 0; y < Y; y++)
                    if (lines[x][y] == '#')
                        points.Add(new Point(x, y));

            int counter = 0;
            foreach (Point point in points)
                for (ushort dx = 1; point.X + dx < X; dx++)
                    for (ushort dy = 0; point.Y + dy < Y; dy++)
                        if (points.Contains(new Point((ushort)(point.X + dx), (ushort)(point.Y + dy))) 
                            && points.Contains(new Point((ushort)(point.X - dy), (ushort)(point.Y + dx))) 
                            && points.Contains(new Point((ushort)(point.X + dx - dy), (ushort)(point.Y + dy + dx))))
                            counter++;

            Console.WriteLine(counter);
        }
    }
}
