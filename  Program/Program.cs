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
        // 1. ЗАГРУЗКА НАСТРОЕК
        IConfiguration configuration = new ConfigurationBuilder() 
            .AddJsonFile("appsettings.json")
            .Build();
        
        // 2. ПОЛУЧАЕМ API KEY COINGECKO
        string? apiKey = configuration["CoinGecko:ApiKey"];

        if (apiKey == null)
        {
            throw new Exception("ApiKey не найден в appsettings.json");
        }
        
        // 3. ПОЛУЧАЕМ НАСТРОЙКИ TELEGRAM
        string botToken = configuration["Telegram:BotToken"]!;
        long chatId = long.Parse(configuration["Telegram:ChatId"]!);

        // 4. СОЗДАЁМ HTTP CLIENT
        HttpClient client = new HttpClient();
        // 5. ПОЛУЧАЕМ ЦЕНЫ С COINGECKO
        CoinGeckoService service = new CoinGeckoService(client, apiKey);

        List<PricePoint> prices = await service.GetPricesAsync("bitcoin");
        // 6. АНАЛИЗИРУЕМ ЦЕНЫ
        PatternAnalyzer analyzer = new PatternAnalyzer(3);

        PatternResult pattern = analyzer.FindDoubleBottom(prices);
        
        TradeCalculator calculator = new TradeCalculator();
        
        TelegramBot telegramBot = new TelegramBot(botToken);

        pattern.MatchPercentage = calculator.CalculateMatchPercentage(prices, pattern);

        calculator.CalculateTradeLevels(prices, pattern);
        
        ReportPrinter.Print(prices, pattern);
        
        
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