using aoc._2026;
using Microsoft.Extensions.Configuration;
class Program
{
    static async Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        Console.WriteLine("Current directory: " + Directory.GetCurrentDirectory());

        Console.WriteLine("File exists: " +
            File.Exists("appsettings.Development.json"));

        Console.WriteLine("Cookie: " + config["API:SessionCookie"]);

        string sessionCookie = config["API:SessionCookie"];

        await d3.exec(sessionCookie);
    }
}