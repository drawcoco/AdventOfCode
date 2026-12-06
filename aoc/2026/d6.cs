using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace aoc._2026
{
    public class Led: IEquatable<Led>
    {
        public int X { get; set; } = -1;
        public int Y {  get; set; } = -1;

        public int Id { get; set; }
        public List<int> CloseIds { get; set; } = new();
        public HashSet<Led> CloseElements { get; set; } = new();

        private int _hashCode;

        public Led(int id, string inputs)
        {
            Id = id;
            _hashCode = id;
            CloseIds = inputs.Split(",").Select(Int32.Parse).ToList();
        }

        public override int GetHashCode()
        {
            return _hashCode;
        }

        public override bool Equals(object? obj)
        {
            return obj is Point && Equals((Point)obj);
        }

        public bool Equals(Led? other)
        {
            return _hashCode == other?.GetHashCode();
        }
    }

    public class GridReconstruction
    {
        private record struct Cell(int X, int Y);
        private static readonly Cell[] Directions = { new(0, -1), new(0, 1), new(-1, 0), new(1, 0) };

        private static Dictionary<Led, Cell> positions = new();
        private static Dictionary<Cell, Led> occupied = new();

        private static List<Led> allLeds = new();

        private static long searchedNodes;

        public static Led[,] Reconstruct(Dictionary<int, Led> leds)
        {
            allLeds = leds.Values.ToList();

            positions = new();
            occupied = new();

            searchedNodes = 0;

            Led start = allLeds.OrderByDescending(l => l.CloseElements.Count).First();

            Place(start, new Cell(0, 0));
            Led firstNeighbor = start.CloseElements.OrderByDescending(l => l.CloseElements.Count).First();
            Place(firstNeighbor, new Cell(1, 0));

            Solve();

            int minX = positions.Values.Min(p => p.X);
            int minY = positions.Values.Min(p => p.Y);

            Led[,] grid = new Led[41, 41];

            foreach (var entry in positions)
            {
                Led led = entry.Key;

                int x = entry.Value.X - minX;
                int y = entry.Value.Y - minY;
                led.X = x;
                led.Y = y;

                grid[x, y] = led;
            }

            return grid;
        }

        private static void Place(Led led, Cell cell)
        {
            positions.Add(led, cell);
            occupied.Add(cell, led);
        }

        private static void Remove(Led led, Cell cell)
        {
            positions.Remove(led);
            occupied.Remove(cell);
        }

        private static bool Solve()
        {
            searchedNodes++;

            if (positions.Count == 1681)
                return true;

            Led? bestLed = null;
            List<Cell>? bestCandidates = null;

            foreach (Led led in allLeds)
            {
                if (positions.ContainsKey(led))
                    continue;

                List<Led> knownNeighbors = led.CloseElements.Where(positions.ContainsKey).ToList();

                if (knownNeighbors.Count == 0)
                    continue;

                List<Cell> candidates = GetCandidates(knownNeighbors);

                if (candidates.Count == 0)
                    return false;

                if (bestCandidates == null || candidates.Count < bestCandidates.Count)
                {
                    bestLed = led;
                    bestCandidates = candidates;

                    if (candidates.Count == 1)
                        break;
                }
            }

            if (bestLed == null || bestCandidates == null)
                return false;

            foreach (Cell candidate in bestCandidates)
            {
                if (!FitsGridBounds(candidate))
                    continue;

                Place(bestLed, candidate);

                if (Solve())
                    return true;

                Remove(bestLed, candidate);
            }

            return false;
        }

        private static List<Cell> GetCandidates(List<Led> knownNeighbors)
        {
            Cell origin = positions[knownNeighbors[0]];

            var candidates = new List<Cell>();

            foreach (Cell direction in Directions)
            {
                Cell candidate = new( origin.X + direction.X, origin.Y + direction.Y );

                if (occupied.ContainsKey(candidate))
                    continue;

                bool valid = true;

                foreach (Led neighbor in knownNeighbors.Skip(1))
                {
                    Cell other = positions[neighbor];

                    int distance = Math.Abs(candidate.X - other.X) + Math.Abs(candidate.Y - other.Y);

                    if (distance != 1)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                    candidates.Add(candidate);
            }

            return candidates;
        }

        private static bool FitsGridBounds(Cell candidate)
        {
            int minX = Math.Min(candidate.X, positions.Values.Min(p => p.X));

            int maxX = Math.Max(candidate.X, positions.Values.Max(p => p.X));

            int minY = Math.Min(candidate.Y, positions.Values.Min(p => p.Y));

            int maxY = Math.Max(candidate.Y, positions.Values.Max(p => p.Y));

            int width = maxX - minX + 1;
            int height = maxY - minY + 1;

            if (width > 41 || height > 41)
                return false;

            long available = (long)width * height;

            if (available < positions.Count + 1)
                return false;

            return true;
        }
    }

    public class d6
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/6/input");

            string data = await response.Content.ReadAsStringAsync();
            var lines = data.Split("\n");
            Dictionary<int, Led> leds = new();
            foreach (var line in lines)
            {
                if (line.Contains("-"))
                {
                    var t = line.Split('-');
                    int id = Int32.Parse(t[0]);
                    leds.Add(id, new Led(id, t[1]));
                }
            }

            Dictionary<int, Led> didntExistElements;
            do
            {
                didntExistElements = new();
                foreach (Led led in leds.Values)
                {
                    foreach (int id in led.CloseIds)
                    {
                        if (leds.TryGetValue(id, out Led? found))
                        {
                            led.CloseElements.Add(found);
                            found.CloseElements.Add(led);
                            found.CloseIds.Add(led.Id);
                        }
                        else
                        {
                            try
                            {
                                didntExistElements.Add(id, new Led(id, led.Id.ToString()));
                            }
                            catch
                            {
                                if (!didntExistElements[id].CloseIds.Contains(led.Id))
                                {
                                    didntExistElements[id].CloseIds.Add(led.Id);
                                    didntExistElements[id].CloseElements.Add(led);
                                }
                            }
                        }
                    }
                }
                leds = leds.Concat(didntExistElements).GroupBy(e => e.Key).ToDictionary(e => e.Key, e => e.Last().Value);
            } while (didntExistElements.Count > 0);

            Led[,] grid = GridReconstruction.Reconstruct(leds);

            for (int y = 0; y < 41; y++)
            {
                for (int x = 0; x < 41; x++)
                {
                    if (new int[] { 1, 2, 3, 2026 }.Contains(grid[x, y].Id))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                    }

                    Console.Write($"{grid[x, y].Id, 5}");
                }
                Console.WriteLine();
            }

            Console.WriteLine(grid[20,20].Id);
        }
    }
}
