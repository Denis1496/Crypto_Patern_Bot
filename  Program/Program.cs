using System.Diagnostics;
using CryptoPatternBot.ConsoleUI;
using CryptoPatternBot.Models;
using CryptoPatternBot.Services;
using Program.Services;
using Microsoft.Extensions.Configuration;
using CryptoPatternBot.Telegram;

namespace CryptoPatternBot;

class Program
{
    static async Task Main(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
        
        string? apiKey = configuration["CoinGecko:ApiKey"];

        if (apiKey == null)
        {
            throw new Exception("ApiKey не найден в appsettings.json");
        }
        
        
        string botToken = configuration["Telegram:BotToken"]!;
        long chatId = long.Parse(configuration["Telegram:ChatId"]!);

        HttpClient client = new HttpClient();

        CoinGeckoService service = new CoinGeckoService(client, apiKey);

        List<PricePoint> prices = await service.GetPricesAsync("bitcoin");

        PatternAnalyzer analyzer = new PatternAnalyzer();
        
        Debug.WriteLine("!WasPriceFalling(prices, first)");

        PatternResult pattern = analyzer.FindDoubleBottom(prices);
        
        TradeCalculator calculator = new TradeCalculator();
        
        TelegramBot telegramBot = new TelegramBot(botToken);

        pattern.MatchPercentage = calculator.CalculateMatchPercentage(prices, pattern);

        calculator.CalculateTradeLevels(prices, pattern);
        
        
        Console.WriteLine($"FirstBottomIndex: {pattern.FirstBottomIndex}");
        Console.WriteLine($"PeakIndex: {pattern.PeakIndex}");
        Console.WriteLine($"SecondBottomIndex: {pattern.SecondBottomIndex}");

        Console.WriteLine();

        Console.WriteLine($"FirstBottom: {prices[pattern.FirstBottomIndex].Price}");
        Console.WriteLine($"Peak: {prices[pattern.PeakIndex].Price}");
        Console.WriteLine($"SecondBottom: {prices[pattern.SecondBottomIndex].Price}");
        
        Console.WriteLine($"First = {pattern.FirstBottomIndex}");
        Console.WriteLine($"Peak = {pattern.PeakIndex}");
        Console.WriteLine($"Second = {pattern.SecondBottomIndex}");
        
        
        string message =
            $"""
             📈 DOUBLE BOTTOM НАЙДЕН

             🪙 Монета: Bitcoin

             🎯 Совпадение: {pattern.MatchPercentage:F2}%

             📥 Вход: {pattern.EntryPrice:F2} USD

             💰 Цель: {pattern.TargetPrice:F2} USD

             📅 Первое дно:
             {pattern.FirstBottomIndex:dd.MM.yyyy HH:mm}

             📅 Второе дно:
             {pattern.SecondBottomIndex:dd.MM.yyyy HH:mm}
             """;

        // Отправляем сообщение
        await telegramBot.SendMessage(chatId, message);

        Console.WriteLine();
        Console.WriteLine("Сообщение отправлено в Telegram.");
    }
}