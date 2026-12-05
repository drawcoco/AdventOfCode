using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace aoc._2026
{
    public enum Action
    {
        append,
        multiply,
        divide,
        swap,
        backspace,
        octal
    }

    public class Button
    {
        public Action action;
        public string a;
        public string b;
        public string name;

        public Button(string input)
        {
            input = input.Remove(0, 1).Remove(input.Length - 2, 1);
            name = input;
            if (input.Contains('*'))
            {
                action = Action.multiply;
                a = input.Remove(0, 1);
            }
            else if (input.Contains('-'))
            {
                action = Action.swap;
                var ab = input.Split("->");
                a = ab[0];
                b = ab[1];
            }
            else if (input.Contains('/'))
            {
                action  = Action.divide;
                a = input.Remove(0, 1);
            }
            else if (input == "bksp")
            {
                action = Action.backspace;
            }
            else if (input == "oct")
            {
                action = Action.octal;
            }
            else
            {
                action = Action.append;
                a = input;
            }
        }

        public string doAction(string input)
        {
            if (action == Action.append)
            {
                return input + a;
            }
            else if (action == Action.multiply)
            {
                return (Int32.Parse(input) * Int32.Parse(a)).ToString();
            }
            else if (action == Action.divide)
            {
                return (Int32.Parse(input) / Int32.Parse(a)).ToString();
            }
            else if (action == Action.swap)
            {
                return input.Replace(a, b);
            }
            else if (action == Action.backspace)
            {
                string value = input.Remove(input.Length - 1, 1);
                return value.Length > 0 ? value : "0";
            }
            else if (action == Action.octal)
            {
                return Convert.ToString(Int32.Parse(input), 8);
            }

            return "0";
        }
    }

    public class d5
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
            var response = await client.GetAsync("https://adventofcode.com/2026/day/5/input");

            string data = await response.Content.ReadAsStringAsync();
            List<string> possibilities = data.Split("\n")[0].Split(" ").ToList();
            List<Button> buttons = new();
            foreach (string possibility in possibilities)
            {
                buttons.Add(new Button(possibility));
            }

            HashSet<int> results = new();

            recurse(results, buttons, "0");

            Console.WriteLine(results.Sum());
        }

        public static void recurse(HashSet<int> results, List<Button> buttons, string value, int deep = 0)
        {
            foreach (Button button in buttons)
            {
                Console.WriteLine(deep + "  " + button.name);

                string nextValue = button.doAction(value).TrimStart('0');
                nextValue = nextValue.Length > 0 ? nextValue : "0";
                int intNextValue = int.Parse(nextValue);

                if (results.Contains(intNextValue) || nextValue.Length > 4)
                    continue;

                results.Add(intNextValue);
                recurse(results, buttons, nextValue, deep + 1);
            }
        }
    }
}
