namespace CryptoPatternBot.ConsoleUI;
using CryptoPatternBot.Models;
using CryptoPatternBot.Services;
using Microsoft.Extensions.Configuration;

public class ReportPrinter
{
      public static void Print(List<PricePoint> prices, PatternResult pattern)
    {
        Console.Clear();

        Console.WriteLine("==============================================================");
        Console.WriteLine("                 CRYPTO PATTERN BOT");
        Console.WriteLine("==============================================================");
        Console.WriteLine();

        if (!pattern.IsFound)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Паттерн Double Bottom не найден.");

            Console.ResetColor();

            return;
        }

        PricePoint firstBottom = prices[pattern.FirstBottomIndex];
        PricePoint peak = prices[pattern.PeakIndex];
        PricePoint secondBottom = prices[pattern.SecondBottomIndex];

        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("Паттерн найден!");

        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("--------------------------------------------------------------");
        Console.WriteLine("                 НАЙДЕННЫЕ ТОЧКИ");
        Console.WriteLine("--------------------------------------------------------------");

        Console.WriteLine(
            $"Первое дно : {firstBottom.Time:dd.MM.yyyy HH:mm} | {firstBottom.Price:F2} USD");

        Console.WriteLine(
            $"Вершина    : {peak.Time:dd.MM.yyyy HH:mm} | {peak.Price:F2} USD");

        Console.WriteLine(
            $"Второе дно : {secondBottom.Time:dd.MM.yyyy HH:mm} | {secondBottom.Price:F2} USD");

        Console.WriteLine();

        Console.WriteLine("--------------------------------------------------------------");
        Console.WriteLine("                 ТОРГОВЫЕ УРОВНИ");
        Console.WriteLine("--------------------------------------------------------------");

        Console.WriteLine($"Совпадение : {pattern.MatchPercentage:F2}%");
        Console.WriteLine($"Вход       : {pattern.EntryPrice:F2} USD");
        Console.WriteLine($"Выход      : {pattern.TargetPrice:F2} USD");

        Console.WriteLine();

        Console.WriteLine("--------------------------------------------------------------");
        Console.WriteLine("               СХЕМА DOUBLE BOTTOM");
        Console.WriteLine("--------------------------------------------------------------");

        Console.WriteLine();

        Console.WriteLine($"                 {peak.Price:F2}");
        Console.WriteLine("                    ●");
        Console.WriteLine("                   / \\");
        Console.WriteLine("                  /   \\");
        Console.WriteLine("                 /     \\");
        Console.WriteLine("                /       \\");
        Console.WriteLine("               /         \\");
        Console.WriteLine($" {firstBottom.Price:F2} ●           ● {secondBottom.Price:F2}");

        Console.WriteLine();

        Console.WriteLine("--------------------------------------------------------------");
        Console.WriteLine("                    ИТОГ");
        Console.WriteLine("--------------------------------------------------------------");

        Console.WriteLine($"Совпадение : {pattern.MatchPercentage:F2}%");
        Console.WriteLine($"Вход       : {pattern.EntryPrice:F2} USD");
        Console.WriteLine($"Выход      : {pattern.TargetPrice:F2} USD");

        Console.WriteLine();

        Console.WriteLine("==============================================================");
    }
}
