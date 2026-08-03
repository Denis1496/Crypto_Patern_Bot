using System.Diagnostics;
using CryptoPatternBot.Models;

namespace Program.Services;

public class PatternAnalyzer
{
    private readonly int _order;
    public PatternAnalyzer(int order = 12)
    {
        if(order < 1) throw new ArgumentException("Order must be at least 12");
        _order = order;
    }

    public PatternResult FindDoubleBottom(List<PricePoint> prices)
    {
        PatternResult result = new PatternResult();

        if (prices.Count < _order * 2 + 1) // Чтобы определить, является ли точка локальным минимумом, мы сравниваем её с 12 соседями слева и 12 соседями справа
            return result;

        List<int> minima = FindLocalMinima(prices);
        List<int> maxima = FindLocalMaxima(prices);
        // ===== ОТЛАДКА =====
        Console.WriteLine($"Минимумов найдено: {minima.Count}");
        Console.WriteLine($"Максимумов найдено: {maxima.Count}");
        Console.WriteLine();
        Console.WriteLine("Минимумы:");

        foreach (int index in minima)
        {
            Console.WriteLine($"{index} | {prices[index].Time:dd.MM.yyyy} | {prices[index].Price}");
        }

        Console.WriteLine();
        Console.WriteLine("Максимумы:");

        foreach (int index in maxima)
        {
            Console.WriteLine($"{index} | {prices[index].Time:dd.MM.yyyy} | {prices[index].Price}");
        }

        Console.WriteLine();
// ===================

        for (int i = 0; i < minima.Count - 1; i++)
        {
            int first = minima[i];
            int second = minima[i + 1];

            if (!WasPriceFalling(prices, first))
                continue;
            
            int peak = FindPeakBetween(maxima, first, second);

            if (peak == -1)
                continue;

            decimal firstPrice = prices[first].Price;
            decimal secondPrice = prices[second].Price;

            decimal difference = Math.Abs(firstPrice - secondPrice) / firstPrice;

            if (difference < 0.1m) // difference можно изменить в зависимости от полученных результатов, когда поймем что такакая разница оптимальна
            {
                result.IsFound = true;
                result.FirstBottomIndex = first;
                result.SecondBottomIndex = second;
                result.PeakIndex = peak;

                return result;
            }
        }

        return result;
    }

    private List<int> FindLocalMinima(List<PricePoint> prices)
    {
        List<int> minima = new List<int>();

        for (int i = _order; i < prices.Count - _order; i++)
        {
            bool isMinimum = true;

            for (int j = i - _order; j <= i + _order; j++)
            {
                if (j == i)
                    continue;

                if (prices[j].Price < prices[i].Price)
                {
                    isMinimum = false;
                    break;
                }
            }

            if (isMinimum)
                minima.Add(i);
        }

        return minima;
    }

    private List<int> FindLocalMaxima(List<PricePoint> prices)
    {
        List<int> maxima = new();

        for (int i = _order; i < prices.Count - _order; i++)
        {
            bool isMaximum = true;

            for (int j = i - _order; j <= i + _order; j++)
            {
                if (j == i)
                    continue;

                if (prices[j].Price > prices[i].Price)
                {
                    isMaximum = false;
                    break;
                }
            }

            if (isMaximum)
                maxima.Add(i);
        }

        return maxima;
    }

    private bool WasPriceFalling(List<PricePoint> prices, int index)
    {
        if (index < _order)
            return false;

        for (int i = index - _order; i < index; i++)
        {
            if (prices[i + 1].Price > prices[i].Price * 1.01m)
                return false;
        }

        return true;
    }

    private int FindPeakBetween(List<int> maxima, int first, int second)
    {
        foreach (int peak in maxima)
        {
            if (peak > first && peak < second)
                return peak;
        }

        return -1;
    }
}