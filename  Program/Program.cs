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
        
        CoinGeckoService service = new CoinGeckoService(client, apiKey);

        var prices = await service.GetPricesAsync("bitcoin");

        Console.WriteLine("Получено цен: " + prices.Count);

        PatternAnalyzer analyzer = new PatternAnalyzer();

        PatternResult pattern = analyzer.FindDoubleBottom(prices);

        if (!pattern.IsFound)
        {
            Console.WriteLine("Паттерн не найден.");
            return;
        }

        TradeCalculator calculator = new TradeCalculator();

        pattern.MatchPercentage = calculator.CalculateMatchPercentage(prices, pattern);

        calculator.CalculateTradeLevels(prices, pattern);

        Console.WriteLine();
        Console.WriteLine("Паттерн найден!");
        Console.WriteLine($"Совпадение: {pattern.MatchPercentage:F2}%");
        Console.WriteLine($"Вход: {pattern.EntryPrice}");
        Console.WriteLine($"Выход: {pattern.TargetPrice}");
    }
}