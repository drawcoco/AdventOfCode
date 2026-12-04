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

        string sessionCookie = config["API:SessionCookie"];

        await d2.exec(sessionCookie);
    }
}