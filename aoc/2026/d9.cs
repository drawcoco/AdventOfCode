using System.Net;

namespace aoc._2026
{
    public class d9
    {
        //     A
        //    ___
        //  B | | C
        //    ---
        //     D
        //    
        //    AABBCCDD
        //    0 = unknown
        //    1 = has to connect
        //    2 = blocked

        public const int UNKNOWN = 0;
        public const int CONNECTED = 1;
        public const int BLOCKED = 2;

        public static async Task exec(string secret)
        {
            var cookies = new CookieContainer();
            cookies.Add(
                new Uri("https://adventofcode.com"),
                new Cookie("session", secret)
            );
            var handler = new HttpClientHandler { CookieContainer = cookies, UseCookies = true };
            using var client = new HttpClient(handler);
            var response = await client.GetAsync("https://adventofcode.com/2026/day/9/input");

            string data = await response.Content.ReadAsStringAsync();
                //"..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........\n";
                //"...\n.#.\n...\n";
            var lines = data.Split("\n");

            int Y = lines.Length-1;
            int X = lines[0].Length;

            Dictionary<(int, int), byte> map = new();

            double cost = 0;

            for (int x = 0; x < X; x++)
            {
                for (int y = 0; y < Y; y++)
                {
                    var abcd = charToABCD(lines[x][y]);

                    cost += getCost(x, y, lines[x][y]);

                    byte value = getValue(abcd.a, abcd.b, abcd.c, abcd.d);
                    map.Add((x, y), value);
                }
            }

            bool working = true;
            while (working)
            {
                working = false;

                for (int x = 0; x < X; x++)
                {
                    for (int y = 0; y < Y; y++)
                    {
                        if (map.TryGetValue((x, y), out byte value))
                        {
                            if (value == 0)
                            {
                                int na = BLOCKED;
                                int nb = BLOCKED;
                                int nc = BLOCKED;
                                int nd = BLOCKED;
                                if (map.TryGetValue((x - 1, y), out byte byteA))
                                    na = getD(byteA);
                                if (map.TryGetValue((x, y - 1), out byte byteB))
                                    nb = getC(byteB);
                                if (map.TryGetValue((x, y + 1), out byte byteC))
                                    nc = getB(byteC);
                                if (map.TryGetValue((x + 1, y), out byte byteD))
                                    nd = getA(byteD);

                                char newChar = ABCDToChar(na, nb, nc, nd);
                                if (newChar != '.' && newChar != '#')
                                {
                                    var abcd = charToABCD(newChar);
                                    map[(x, y)] = getValue(abcd.a, abcd.b, abcd.c, abcd.d);
                                    Console.WriteLine($"set char at coordinate ({x:D3}, {y:D3}) to value '{newChar}'");
                                    working = true;
                                    cost += getCost(x, y, newChar);
                                }
                            }
                        }
                    }
                }
                
                for (int x = 0; x < X; x++)
                {
                    for (int y = 0; y < Y; y++)
                    {
                        map.TryGetValue((x, y), out byte val);
                        Console.Write(ABCDToChar(getA(val), getB(val), getC(val), getD(val)));
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("----------------------------------------------------------------------------------");
            }


            Console.WriteLine(cost);
        }

        public static int getA(byte value)
        {
            return (value >> 6 & 0x03);
        }

        public static int getB(byte value)
        {
            return (value >> 4 & 0x03);
        }

        public static int getC(byte value)
        {
            return (value >> 2 & 0x03);
        }

        public static int getD(byte value)
        {
            return (value & 0x03);
        }

        public static byte getValue(int a, int b, int c, int d)
        {
            return (byte) (a << 6 | b << 4 | c << 2 | d);
        }

        public static (int a, int b, int c, int d) charToABCD(char chara)
        {
            int a = 0;
            int b = 0;
            int c = 0;
            int d = 0;
            switch (chara)
            {
                case '#':
                    a = 2;
                    b = 2;
                    c = 2;
                    d = 2;
                    break;
                case 'F':
                    a = 2;
                    b = 2;
                    c = 1;
                    d = 1;
                    break;
                case 'J':
                    a = 1;
                    b = 1;
                    c = 2;
                    d = 2;
                    break;
                case 'L':
                    a = 1;
                    b = 2;
                    c = 1;
                    d = 2;
                    break;
                case '7':
                    a = 2;
                    b = 1;
                    c = 2;
                    d = 1;
                    break;
                case '|':
                    a = 1;
                    b = 2;
                    c = 2;
                    d = 1;
                    break;
                case '-':
                    a = 2;
                    b = 1;
                    c = 1;
                    d = 2;
                    break;
            }

            return (a, b, c, d);
        }

        public static char ABCDToChar(int a, int b, int c, int d)
        {
            List<int> t = new() { a, b, c, d };

            if (t.Count(e => e == BLOCKED) == 4)
            {
                return '#';
            }

            if (t.Count(e => e == CONNECTED) == 2)
            {
                if (a == CONNECTED)
                {
                    if (b == CONNECTED)
                        return 'J';
                    if (c == CONNECTED)
                        return 'L';
                    return '|';
                }
                if (b == CONNECTED)
                {
                    if (c == CONNECTED)
                        return '-';
                    return '7';
                }
                return 'F';
            }

            if (t.Count(e => e == BLOCKED) == 2)
            {
                if (a == BLOCKED)
                {
                    if (b == BLOCKED)
                        return 'F';
                    if (c == BLOCKED)
                        return '7';
                    return '-';
                }
                if (b == BLOCKED)
                {
                    if (c == BLOCKED)
                        return '|';
                    return 'L';
                }
                return 'J';
            }

            return '.';
        }

        public static double getCost(int x, int y, char c)
        {
            int baseValue = c == '|' ? 2 : c == '-' ? 3 : c == 'F' ? 5 : c == '7' ? 7 : c == 'L' ? 11 : c == 'J' ? 13 : 0;
            int mult = 1+x+1000*y;
            return baseValue * mult;
        }
    }
}
