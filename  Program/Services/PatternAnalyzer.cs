using CryptoPatternBot.Models;

namespace CryptoPatternBot.Services;

public class PatternAnalyzer
{
    private const int Order = 5;

    public PatternResult FindDoubleBottom(List<PricePoint> prices)
    {
        PatternResult result = new PatternResult();

        if (prices.Count < Order * 2)
            return result;

        List<int> minima = FindLocalMinima(prices);
        List<int> maxima = FindLocalMaxima(prices);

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

            decimal difference =
                Math.Abs(firstPrice - secondPrice) / firstPrice;

            if (difference < 0.05m)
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
        List<int> minima = new();

        for (int i = Order; i < prices.Count - Order; i++)
        {
            bool isMinimum = true;

            for (int j = i - Order; j <= i + Order; j++)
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

        for (int i = Order; i < prices.Count - Order; i++)
        {
            bool isMaximum = true;

            for (int j = i - Order; j <= i + Order; j++)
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
        if (index < Order)
            return false;

        for (int i = index - Order; i < index; i++)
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