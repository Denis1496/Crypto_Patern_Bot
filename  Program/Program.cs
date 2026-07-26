using CryptoPatternBot.ConsoleUI;
using CryptoPatternBot.Models;
using CryptoPatternBot.Services;
using Microsoft.Extensions.Configuration;
namespace CryptoPatternBot;

class Program
{
    static async Task Main(string[] args)
    {
        string apiKey = "jj";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("API ключ не найден!");
            return;
        }

        HttpClient client = new HttpClient();

        CoinGeckoService service =
            new CoinGeckoService(client, apiKey);

        List<PricePoint> prices =
            await service.GetPricesAsync("bitcoin");

        PatternAnalyzer analyzer =
            new PatternAnalyzer();

        PatternResult pattern =
            analyzer.FindDoubleBottom(prices);

        TradeCalculator calculator =
            new TradeCalculator();

        pattern.MatchPercentage =
            calculator.CalculateMatchPercentage(prices, pattern);

        calculator.CalculateTradeLevels(prices, pattern);

        ReportPrinter.Print(prices, pattern);
    }
}