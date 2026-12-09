using System.Net;
using System.Xml.Linq;

namespace aoc._2026
{
    public enum type
    {
        at,
        between,
        shift,
        opposite
    }

    public class Coordinate
    {
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;

        public Coordinate(string input)
        {
            var coords = input.Split(',');
            X = int.Parse(coords[0]);
            Y = int.Parse(coords[1]);
        }

        public Coordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static Coordinate operator +(Coordinate a, Coordinate b)
        {
            return new Coordinate(a.X + b.X, a.X + b.X);
        }

        public static Coordinate operator -(Coordinate a, Coordinate b)
        {
            return new Coordinate(a.X - b.X, a.X - b.X);
        }

        public static Coordinate operator *(Coordinate a, int b)
        {
            return new Coordinate(a.X * b, a.X * b);
        }

        public static Coordinate operator /(Coordinate a, int b)
        {
            return new Coordinate(a.X / b, a.X / b);
        }
    }

    public class Instruction
    {
        private static type[] desiredOrder = {type.at, type.shift, type.between, type.opposite};

        public type Type { get; set; }

        public string Name { get; set; }
        public Coordinate Coordinate { get; set; }

        public string RefA { get; set; }
        public string RefB { get; set; }

        public Instruction(type type, string name, Coordinate coordinate, string refA, string refB)
        {
            Type = type;
            Name = name;
            Coordinate = coordinate;
            RefA = refA;
            RefB = refB;
        }

        public Coordinate getValue(List<(string, Instruction)> instructions)
        {
            Console.WriteLine($"looking at {Name}");

            if (Type == type.at)
            {
                return Coordinate;
            }

            if (Type == type.between)
            {
                var a = instructions.Where(e => e.Item1 == RefA).Where(e => e.Item2.RefA != Name && e.Item2.RefB != Name).OrderBy(e => Array.IndexOf(desiredOrder, e.Item2.Type)).First();
                var b = instructions.Where(e => e.Item1 == RefB).Where(e => e.Item2.RefA != Name && e.Item2.RefB != Name).OrderBy(e => Array.IndexOf(desiredOrder, e.Item2.Type)).First();

                return (a.Item2.getValue(instructions) + b.Item2.getValue(instructions)) / 2;
            }

            if (Type == type.shift)
            {
                var a = instructions.Where(e => e.Item1 == RefA).Where(e => e.Item2.RefA != Name && e.Item2.RefB != Name).OrderBy(e => Array.IndexOf(desiredOrder, e.Item2.Type)).First();

                return a.Item2.getValue(instructions) + Coordinate;
            }

            if (Type == type.opposite)
            {
                var a = instructions.Where(e => e.Item1 == RefA).Where(e => e.Item2.RefA != Name && e.Item2.RefB != Name).OrderBy(e => Array.IndexOf(desiredOrder, e.Item2.Type)).First();
                var b = instructions.Where(e => e.Item1 == RefB).Where(e => e.Item2.RefA != Name && e.Item2.RefB != Name).OrderBy(e => Array.IndexOf(desiredOrder, e.Item2.Type)).First();

                return a.Item2.getValue(instructions) * 2 - b.Item2.getValue(instructions);
            }

            Console.WriteLine($"what are you ??? {Name}");
            return new Coordinate(0, 0);
        }
    }

    public static class d7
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/7/input");

            string data = await response.Content.ReadAsStringAsync();
            var lines = data.Split("\n").Where(e => !String.IsNullOrEmpty(e));

            List<(string, Instruction)> instructions = new();

            foreach (var line in lines)
            {
                instructions.AddRange(createInstructions(line).Select(e => (e.Name, e)));
            }

            Coordinate result = instructions.First(e => e.Item1 == "X").Item2.getValue(instructions);

            Console.WriteLine($"{result.X}  {result.Y}");
        }

        public static List<Instruction> createInstructions(string input)
        {
            Console.WriteLine(input);

            List<Instruction> instructions = new();

            if (input.Contains(" is at "))
            {
                var nameAndCoo = input.Split(" is at ");

                instructions.Add(new(
                    type.at,
                    nameAndCoo[0],
                    new(nameAndCoo[1]),
                    "",
                    ""
                ));
            }
            else if (input.Contains(" is between "))
            {
                var nameAndRefs = input.Split(" is between ");
                var refs = nameAndRefs[1].Split(" and ");

                instructions.Add(new(
                    type.between,
                    nameAndRefs[0],
                    null,
                    refs[0],
                    refs[1]
                ));

                instructions.Add(new(
                    type.opposite,
                    refs[0],
                    null,
                    nameAndRefs[0],
                    refs[1]
                ));

                instructions.Add(new(
                    type.opposite,
                    refs[1],
                    null,
                    nameAndRefs[0],
                    refs[0]
                ));
            }
            else
            {
                var nameAndOther = input.Split(" is ");
                var deltaAndRef = nameAndOther[1].Split(" from ");

                instructions.Add(new(
                    type.shift,
                    nameAndOther[0],
                    new(deltaAndRef[0]),
                    deltaAndRef[1],
                    ""
                ));

                instructions.Add(new(
                    type.shift,
                    deltaAndRef[1],
                    new Coordinate(0, 0) - new Coordinate(deltaAndRef[0]),
                    nameAndOther[0],
                    ""
                ));
            }

            return instructions;
        }

    }
}
