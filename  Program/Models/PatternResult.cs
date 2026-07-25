namespace CryptoPatternBot.Models;

public class PatternResult
{
    // Найден ли паттерн
    public bool IsFound { get; set; }

    // Индекс первого минимума
    public int FirstBottomIndex { get; set; }

    // Индекс максимума между минимумами
    public int PeakIndex { get; set; }

    // Индекс второго минимума
    public int SecondBottomIndex { get; set; }

    // Процент совпадения паттерна
    public double MatchPercentage { get; set; }

    // Цена входа
    public decimal? EntryPrice { get; set; }

    // Целевая цена выхода
    public decimal? TargetPrice { get; set; }
}